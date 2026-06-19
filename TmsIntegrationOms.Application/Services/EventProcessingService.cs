using System.Text.Json;
using TmsIntegrationOms.Application.Interfaces;
using TmsIntegrationOms.Domain.Dtos;
using TmsIntegrationOms.Domain.Entities;
using TmsIntegrationOms.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace TmsIntegrationOms.Application.Services;

public class EventProcessingService
{
    private static readonly OrderStatus[] EvidenceMilestones =
    {
        OrderStatus.COLLECTED,
        OrderStatus.NOT_COLLECTED,
        OrderStatus.DELIVERED,
        OrderStatus.NOT_DELIVERED,
        OrderStatus.RETURNED,
        OrderStatus.NOT_RETURNED
    };
    private static readonly OrderStatus[] VisitIncrementingStatuses =
    {
        OrderStatus.DELIVERED,
        OrderStatus.NOT_DELIVERED
    };
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderHistoryRepository _historyRepository;
    private readonly IEvidenceStorageService _evidenceStorageService;
    private readonly INotificationDispatcher _notificationDispatcher;
    private readonly IEventQueue _eventQueue;
    private readonly OrderStatusStateMachine _stateMachine;
    private readonly VisitCounterPolicy _visitCounterPolicy;
    private readonly TmsWebhookValidator _validator;
    private readonly ILogger<EventProcessingService> _logger;
    
    public EventProcessingService(IOrderRepository orderRepository, IOrderHistoryRepository historyRepository, IEvidenceStorageService evidenceStorageService,
        INotificationDispatcher notificationDispatcher, IEventQueue eventQueue, OrderStatusStateMachine stateMachine,
        VisitCounterPolicy visitCounterPolicy, TmsWebhookValidator validator, ILogger<EventProcessingService> logger)
    {
        _orderRepository = orderRepository;
        _historyRepository = historyRepository;
        _evidenceStorageService = evidenceStorageService;
        _notificationDispatcher = notificationDispatcher;
        _eventQueue = eventQueue;
        _stateMachine = stateMachine;
        _visitCounterPolicy = visitCounterPolicy;
        _validator = validator;
        _logger = logger;
    }
    
    public async Task ProcessAsync(TmsEventEnvelope envelope, CancellationToken ct)
    {
        var payload = envelope.Payload;
        _validator.Validate(payload);

        var order = await _orderRepository.GetOrCreateAsync(payload);

        var applied = false;
        string? rejectionReason;

        if (!_stateMachine.CanTransition(order.Status, payload.Status!.Value, out rejectionReason))
        {
            _logger.LogWarning(
                "Evento {Status} para pedido {OrderNumber} RECHAZADO: {Reason}",
                payload.Status, order.OrderNumber, rejectionReason);
        }
        else
        {
            order.Status = payload.Status!.Value;
            order.SubStatus = payload.SubStatus;
            order.UpdatedAt = DateTime.UtcNow;
            applied = true;

            if (VisitIncrementingStatuses.Contains(payload.Status!.Value))
            {
                order.DeliveryAttemptCount++;

                if (_visitCounterPolicy.HasReachedReturnThreshold(order))
                    await EmitAutoReturnEventAsync(order, ct);
            }

            await _orderRepository.UpsertAsync(order);
        }

        var historyEntry = new OrderHistoryEntry
        {
            OrderNumber = order.OrderNumber,
            Status = payload.Status!.Value,
            SubStatus = payload.SubStatus,
            Source = envelope.Source,
            EventDate = payload.EventDate,
            RawPayloadJson = envelope.RawJson,
            Applied = applied,
            RejectionReason = rejectionReason
        };
        await _historyRepository.AddAsync(historyEntry);

        if (!applied) return;

        if (EvidenceMilestones.Contains(payload.Status!.Value) && payload.Details.Evidences.Count > 0)
        {
            foreach (var evidenceDto in payload.Details.Evidences)
            {
                var evidence = await _evidenceStorageService
                    .StoreEvidenceAsync(order.OrderNumber, evidenceDto, ct);
                order.Evidences.Add(evidence);
            }
            await _orderRepository.UpsertAsync(order);
        }

        await _notificationDispatcher.DispatchAsync(order, historyEntry, ct);
    }
    
    private async Task EmitAutoReturnEventAsync(Order order, CancellationToken ct)
    {
        var syntheticPayload = new TmsEventPayload
        {
            ServiceType = "RETURN",
            DispatchType = "REVERSE",
            Status = OrderStatus.TO_BE_RETURN,
            SubStatus = "AUTO_MAX_DELIVERY_ATTEMPTS_REACHED",
            EventDate = DateTime.UtcNow,
            Details = new TmsEventDetails
            {
                OrderNumber = order.OrderNumber,
                TrackingNumber = order.TrackingNumber,
                ClientCode = order.ClientCode,
                ClientName = order.ClientName,
                Comments = $"Auto-generado: se alcanzaron {order.DeliveryAttemptCount} intentos."
            }
        };

        var envelope = new TmsEventEnvelope
        {
            Payload = syntheticPayload,
            RawJson = JsonSerializer.Serialize(syntheticPayload),
            Source = "SYSTEM_AUTO"
        };

        _logger.LogInformation(
            "Pedido {OrderNumber} alcanzó {Count} intentos. Auto-emitiendo TO_BE_RETURN.",
            order.OrderNumber, order.DeliveryAttemptCount);

        await _eventQueue.EnqueueAsync(envelope, ct);
    }
}