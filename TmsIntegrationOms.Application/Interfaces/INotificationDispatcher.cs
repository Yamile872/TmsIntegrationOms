using TmsIntegrationOms.Domain.Entities;
namespace TmsIntegrationOms.Application.Interfaces;

public interface INotificationDispatcher
{
    Task DispatchAsync(Order order, OrderHistoryEntry latestEvent, CancellationToken ct);
}