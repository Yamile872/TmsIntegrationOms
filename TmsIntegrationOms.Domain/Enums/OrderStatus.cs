namespace TmsIntegrationOms.Domain.Enums;

public enum OrderStatus
{
    PLANNING = 0,
    STARTED,
    AT_PICKUP_POINT,
    COLLECTED,
    NOT_COLLECTED,
    DELIVERED,
    NOT_DELIVERED,
    TO_BE_RETURN,
    RETURNED,
    NOT_RETURNED
}