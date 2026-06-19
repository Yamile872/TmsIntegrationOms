namespace TmsIntegrationOms.Domain.Dtos;

public class TmsEventEnvelope
{
    public Guid EventId { get; set; } = Guid.NewGuid();
    public TmsEventPayload Payload { get; set; } = new();
    public string RawJson { get; set; } = string.Empty;
    public string Source { get; set; } = "TMS";
    public int Attempt { get; set; } = 1;
}