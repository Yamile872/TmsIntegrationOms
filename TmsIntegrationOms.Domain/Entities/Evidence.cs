namespace TmsIntegrationOms.Domain.Entities;

public class Evidence
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string OrderNumber { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string SourceUrl { get; set; } = string.Empty;
    public string? StoredUrl { get; set; }
    public DateTime StoredAt { get; set; }
}