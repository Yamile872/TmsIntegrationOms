namespace TmsIntegrationOms.Domain.Entities;

public class DeadLetterEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string OrderNumber { get; set; } = string.Empty;
    public string PayloadJson { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public int Attempts { get; set; }
    public DateTime FailedAt { get; set; } = DateTime.UtcNow;
}