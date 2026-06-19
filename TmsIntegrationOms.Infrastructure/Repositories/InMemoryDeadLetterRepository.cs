using System.Collections.Concurrent;
using TmsIntegrationOms.Application.Interfaces;
using TmsIntegrationOms.Domain.Entities;

namespace TmsIntegrationOms.Infrastructure.Repositories;

public class InMemoryDeadLetterRepository : IDeadLetterRepository
{
    private readonly ConcurrentDictionary<Guid, DeadLetterEntry> _deadLetters = new();

    public Task AddAsync(DeadLetterEntry entry)
    {
        _deadLetters[entry.Id] = entry;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<DeadLetterEntry>> GetAllAsync()
    {
        IReadOnlyList<DeadLetterEntry> list = _deadLetters.Values.OrderBy(e => e.FailedAt).ToList();
        return Task.FromResult(list);
    }

    public Task<DeadLetterEntry?> GetAsync(Guid id)
        => Task.FromResult(_deadLetters.TryGetValue(id, out var entry) ? entry : null);

    public Task RemoveAsync(Guid id)
    {
        _deadLetters.TryRemove(id, out _);
        return Task.CompletedTask;
    }
}