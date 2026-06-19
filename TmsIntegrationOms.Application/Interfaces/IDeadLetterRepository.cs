using TmsIntegrationOms.Domain.Entities;
namespace TmsIntegrationOms.Application.Interfaces;

public interface IDeadLetterRepository
{
    Task AddAsync(DeadLetterEntry entry);
    Task<IReadOnlyList<DeadLetterEntry>> GetAllAsync();
    Task<DeadLetterEntry?> GetAsync(Guid id);
    Task RemoveAsync(Guid id);
}