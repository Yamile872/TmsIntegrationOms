using TmsIntegrationOms.Domain.Dtos;
namespace TmsIntegrationOms.Application.Interfaces;

public interface IEventQueue
{
    ValueTask EnqueueAsync(TmsEventEnvelope envelope, CancellationToken ct = default);
    IAsyncEnumerable<TmsEventEnvelope> ReadAllAsync(CancellationToken ct);
}