using TmsIntegrationOms.Domain.Dtos;
using TmsIntegrationOms.Domain.Entities;
namespace TmsIntegrationOms.Application.Interfaces;

public interface IEvidenceStorageService
{
    Task<Evidence> StoreEvidenceAsync(string orderNumber, TmsEvidenceDto evidenceDto, CancellationToken ct);
}