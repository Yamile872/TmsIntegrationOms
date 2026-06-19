using TmsIntegrationOms.Domain.Entities;
namespace TmsIntegrationOms.Application.Services;

public class VisitCounterPolicy
{
    private readonly int _threshold;

    public VisitCounterPolicy(int threshold = 3)
    {
        _threshold = threshold;
    }

    public bool HasReachedReturnThreshold(Order order) => 
        order.DeliveryAttemptCount == _threshold;
}