using TmsIntegrationOms.Domain.Enums;

namespace TmsIntegrationOms.Domain.Entities;

public class OrderHistoryEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string OrderNumber { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public string? SubStatus { get; set; }
    public string Source { get; set; } = "TMS";
    public DateTime EventDate { get; set; }
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
    public bool Applied { get; set; }
    public string? RejectionReason { get; set; }
    public string RawPayloadJson { get; set; } = string.Empty;
}