using TmsIntegrationOms.Domain.Dtos;
using TmsIntegrationOms.Domain.Enums;

namespace TmsIntegrationOms.Application.Services;

public class TmsWebhookValidator
{
    public void Validate(TmsEventPayload? payload)
    {
        if (payload is null)
            throw new ArgumentNullException(nameof(payload), 
                "El cuerpo del webhook no pudo ser interpretado.");

        if (string.IsNullOrWhiteSpace(payload.Details?.OrderNumber))
            throw new ArgumentException("'details.orderNumber' es obligatorio.");

        if (string.IsNullOrWhiteSpace(payload.Details?.TrackingNumber))
            throw new ArgumentException("'details.trackingNumber' es obligatorio.");

        if (string.IsNullOrWhiteSpace(payload.Details?.ClientCode))
            throw new ArgumentException("'details.clientCode' es obligatorio.");

        if (payload.EventDate == default)
            throw new ArgumentException("'eventDate' es obligatorio y debe ser una fecha válida.");
        
        if (payload.Status is null)
            throw new ArgumentException("'status' es obligatorio.");
        
        if (!Enum.IsDefined(typeof(OrderStatus), payload.Status))
            throw new ArgumentException($"'status' con valor '{payload.Status}' no es válido.");
    }
}