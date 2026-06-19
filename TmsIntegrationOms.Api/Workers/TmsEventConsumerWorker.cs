using TmsIntegrationOms.Application.Interfaces;
using TmsIntegrationOms.Application.Services;
using TmsIntegrationOms.Domain.Entities;

namespace TmsIntegrationOms.TmsIntegrationOms.Api.Workers;

public class TmsEventConsumerWorker : BackgroundService
{
    private readonly IEventQueue _eventQueue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IDeadLetterRepository _deadLetterRepository;
    private readonly ILogger<TmsEventConsumerWorker> _logger;
    private const int MaxAttempts = 5;
    
    public TmsEventConsumerWorker(IEventQueue eventQueue, IServiceScopeFactory scopeFactory, IDeadLetterRepository deadLetterRepository, ILogger<TmsEventConsumerWorker> logger)
    {
        _eventQueue = eventQueue;
        _scopeFactory = scopeFactory;
        _deadLetterRepository = deadLetterRepository;
        _logger = logger;
    }
    
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var consumers = Enumerable.Range(1, 3)
            .Select(id => ConsumeLoopAsync(id, stoppingToken));

        return Task.WhenAll(consumers);
    }
    private async Task ConsumeLoopAsync(int consumerId, CancellationToken ct)
    {
        _logger.LogInformation("Consumidor #{ConsumerId} iniciado.", consumerId);

        try
        {
            await foreach (var envelope in _eventQueue.ReadAllAsync(ct))
            {
                using var scope = _scopeFactory.CreateScope();
                var processingService = scope.ServiceProvider
                    .GetRequiredService<EventProcessingService>();

                try
                {
                    await processingService.ProcessAsync(envelope, ct);
                    _logger.LogInformation(
                        "Consumidor #{ConsumerId} procesó {Status} para pedido {OrderNumber}.",
                        consumerId, envelope.Payload.Status, envelope.Payload.Details.OrderNumber);
                }
                catch (Exception ex)
                {
                    await HandleFailureAsync(envelope, ex, ct);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Apagado normal del host
        }
    }
    
    private async Task HandleFailureAsync(
        Domain.Dtos.TmsEventEnvelope envelope, Exception ex, CancellationToken ct)
    {
        if (envelope.Attempt < MaxAttempts)
        {
            envelope.Attempt++;
            var backoff = TimeSpan.FromMilliseconds(200 * Math.Pow(2, envelope.Attempt - 1));

            _logger.LogWarning(ex,
                "Fallo en pedido {OrderNumber}. Reintentando en {Backoff}ms (intento {Attempt}/{Max}).",
                envelope.Payload.Details.OrderNumber, backoff.TotalMilliseconds, 
                envelope.Attempt, MaxAttempts);

            _ = ScheduleRedeliveryAsync(envelope, backoff, ct);
        }
        else
        {
            _logger.LogError(ex,
                "Pedido {OrderNumber} agotó {Max} intentos. Moviendo a Dead Letter.",
                envelope.Payload.Details.OrderNumber, MaxAttempts);

            await _deadLetterRepository.AddAsync(new DeadLetterEntry
            {
                OrderNumber = envelope.Payload.Details.OrderNumber,
                PayloadJson = envelope.RawJson,
                Reason = ex.Message,
                Attempts = envelope.Attempt
            });
        }
    }
    private async Task ScheduleRedeliveryAsync(
        Domain.Dtos.TmsEventEnvelope envelope, TimeSpan backoff, CancellationToken ct)
    {
        try
        {
            await Task.Delay(backoff, ct);
            await _eventQueue.EnqueueAsync(envelope, ct);
        }
        catch (OperationCanceledException)
        {
            // Host apagándose, se descarta el reintento
        }
    }
}