using TmsIntegrationOms.Domain.Enums;
namespace TmsIntegrationOms.Domain.Dtos;

public class TmsEventPayload
{
    public string ServiceType { get; set; } = string.Empty;
    public string DispatchType { get; set; } = string.Empty;
    public OrderStatus? Status { get; set; }
    public string? SubStatus { get; set; }
    public string? VehicleCode { get; set; }
    public string? CourierName { get; set; }
    public TmsEventDetails Details { get; set; } = new();
    public DateTime EventDate { get; set; }
}

public class TmsEventDetails
{
    public string OrderNumber { get; set; } = string.Empty;
    public string TrackingNumber { get; set; } = string.Empty;
    public string ClientCode { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string? ReceivedBy { get; set; }
    public string? Comments { get; set; }
    public List<TmsEvidenceDto> Evidences { get; set; } = new();
}

public class TmsEvidenceDto
{
    public string Label { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}
