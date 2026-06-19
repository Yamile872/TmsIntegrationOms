namespace TmsIntegrationOms.Application.Interfaces;

public interface IIdempotencyStore
{
    Task<bool> TryMarkProcessedAsync(string idempotencyKey);
}