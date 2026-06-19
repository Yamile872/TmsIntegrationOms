using TmsIntegrationOms.Domain.Entities;
namespace TmsIntegrationOms.Application.Interfaces;

public interface IOrderHistoryRepository
{
    Task AddAsync(OrderHistoryEntry entry);
    Task<IReadOnlyList<OrderHistoryEntry>> GetByOrderNumberAsync(string orderNumber);
}