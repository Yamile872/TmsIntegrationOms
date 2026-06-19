using TmsIntegrationOms.Domain.Enums;
namespace TmsIntegrationOms.Domain.Entities;

public class Order
{
    public string OrderNumber { get; set; } = string.Empty;
    public string TrackingNumber { get; set; } = string.Empty;
    public string ClientCode { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string ServiceType { get; set; } = string.Empty;
    public string DispatchType { get; set; } = string.Empty;
    public OrderStatus Status { get; set; } = OrderStatus.PLANNING;
    public string? SubStatus { get; set; }
    public int DeliveryAttemptCount { get; set; }
    public List<Evidence> Evidences { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public bool IsFinal() => 
        Status == OrderStatus.DELIVERED || Status == OrderStatus.RETURNED;
}