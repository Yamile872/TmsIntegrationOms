using TmsIntegrationOms.Domain.Dtos;
using TmsIntegrationOms.Domain.Entities;

namespace TmsIntegrationOms.Application.Interfaces;

public interface IOrderRepository
{
    Task<Order?> GetByOrderNumberAsync(string orderNumber);
    Task<Order> GetOrCreateAsync(TmsEventPayload payload);
    Task UpsertAsync(Order order);
}