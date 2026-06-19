using TmsIntegrationOms.Application.Interfaces;
using TmsIntegrationOms.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace TmsIntegrationOms.Infrastructure.Notifications;

public class MockNotificationDispatcher : INotificationDispatcher
{
    private readonly ILogger<MockNotificationDispatcher> _logger;

    public MockNotificationDispatcher(ILogger<MockNotificationDispatcher> logger)
    {
        _logger = logger;
    }

    public Task DispatchAsync(Order order, OrderHistoryEntry latestEvent, CancellationToken ct)
    {
        _logger.LogInformation(
            "[Notificación] Cliente={ClientCode} Pedido={OrderNumber} Estado={Status} SubEstado={SubStatus}",
            order.ClientCode, order.OrderNumber, latestEvent.Status, latestEvent.SubStatus);

        return Task.CompletedTask;
    }
}