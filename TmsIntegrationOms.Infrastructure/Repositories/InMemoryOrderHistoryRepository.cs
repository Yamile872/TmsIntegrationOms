using System.Collections.Concurrent;
using TmsIntegrationOms.Application.Interfaces;
using TmsIntegrationOms.Domain.Entities;

namespace TmsIntegrationOms.Infrastructure.Repositories;

public class InMemoryOrderHistoryRepository : IOrderHistoryRepository
{
    private readonly ConcurrentDictionary<string, ConcurrentQueue<OrderHistoryEntry>> _history = new();

    public Task AddAsync(OrderHistoryEntry entry)
    {
        var queue = _history.GetOrAdd(entry.OrderNumber, _ => new ConcurrentQueue<OrderHistoryEntry>());
        queue.Enqueue(entry);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<OrderHistoryEntry>> GetByOrderNumberAsync(string orderNumber)
    {
        if (!_history.TryGetValue(orderNumber, out var queue))
            return Task.FromResult<IReadOnlyList<OrderHistoryEntry>>(Array.Empty<OrderHistoryEntry>());

        IReadOnlyList<OrderHistoryEntry> ordered = queue.OrderBy(e => e.RecordedAt).ToList();
        return Task.FromResult(ordered);
    }
}