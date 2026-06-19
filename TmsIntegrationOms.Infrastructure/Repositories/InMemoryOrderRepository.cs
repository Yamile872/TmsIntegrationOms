using System.Collections.Concurrent;
using TmsIntegrationOms.Application.Interfaces;
using TmsIntegrationOms.Domain.Dtos;
using TmsIntegrationOms.Domain.Entities;
using TmsIntegrationOms.Domain.Enums;

namespace TmsIntegrationOms.Infrastructure.Repositories;

public class InMemoryOrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<string, Order> _orders = new();

    public Task<Order?> GetByOrderNumberAsync(string orderNumber)
        => Task.FromResult(_orders.TryGetValue(orderNumber, out var order) ? order : null);

    public Task<Order> GetOrCreateAsync(TmsEventPayload payload)
    {
        var order = _orders.GetOrAdd(payload.Details.OrderNumber, _ => new Order
        {
            OrderNumber = payload.Details.OrderNumber,
            TrackingNumber = payload.Details.TrackingNumber,
            ClientCode = payload.Details.ClientCode,
            ClientName = payload.Details.ClientName,
            ServiceType = payload.ServiceType,
            DispatchType = payload.DispatchType,
            Status = OrderStatus.PLANNING,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        return Task.FromResult(order);
    }

    public Task UpsertAsync(Order order)
    {
        _orders[order.OrderNumber] = order;
        return Task.CompletedTask;
    }
}