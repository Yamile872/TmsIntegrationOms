using TmsIntegrationOms.Domain.Enums;
namespace TmsIntegrationOms.Application.Services;

public class OrderStatusStateMachine
{
    public bool CanTransition(OrderStatus current, OrderStatus next, out string? rejectionReason)
    {
        if (current is OrderStatus.DELIVERED or OrderStatus.RETURNED)
        {
            rejectionReason = 
                $"El pedido ya se encuentra en estado final ({current}); " +
                $"se descarta el evento {next}.";
            return false;
        }

        rejectionReason = null;
        return true;
    }
}