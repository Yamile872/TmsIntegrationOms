using TmsIntegrationOms.Application.Interfaces;
using TmsIntegrationOms.Domain.Dtos;
using TmsIntegrationOms.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace TmsIntegrationOms.Infrastructure.Storage;

public class MockEvidenceStorageService: IEvidenceStorageService
{
    private readonly ILogger<MockEvidenceStorageService> _logger;

    public MockEvidenceStorageService(ILogger<MockEvidenceStorageService> logger)
    {
        _logger = logger;
    }

    public async Task<Evidence> StoreEvidenceAsync(
        string orderNumber, TmsEvidenceDto evidenceDto, CancellationToken ct)
    {
        await Task.Delay(50, ct);

        var storedUrl = $"https://blob.mockstorage.local/evidences/{orderNumber}/{evidenceDto.FileName}";

        _logger.LogInformation(
            "Evidencia '{FileName}' descargada de {SourceUrl} y almacenada en {StoredUrl}.",
            evidenceDto.FileName, evidenceDto.Url, storedUrl);

        return new Evidence
        {
            OrderNumber = orderNumber,
            Label = evidenceDto.Label,
            FileType = evidenceDto.FileType,
            FileName = evidenceDto.FileName,
            SourceUrl = evidenceDto.Url,
            StoredUrl = storedUrl,
            StoredAt = DateTime.UtcNow
        };
    }
}