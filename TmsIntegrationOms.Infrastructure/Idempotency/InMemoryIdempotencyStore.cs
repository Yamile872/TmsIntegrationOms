using System.Collections.Concurrent;
using TmsIntegrationOms.Application.Interfaces;

namespace TmsIntegrationOms.Infrastructure.Idempotency;

public class InMemoryIdempotencyStore : IIdempotencyStore
{
    private readonly ConcurrentDictionary<string, byte> _seenKeys = new();

    public Task<bool> TryMarkProcessedAsync(string idempotencyKey)
        => Task.FromResult(_seenKeys.TryAdd(idempotencyKey, 0));
}