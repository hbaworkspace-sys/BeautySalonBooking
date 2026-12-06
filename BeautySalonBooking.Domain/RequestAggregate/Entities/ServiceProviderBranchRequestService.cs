
using BeautySalonBooking.Domain.Base.Entities;
using BeautySalonBooking.Domain.BranchAggregate.Entities;

namespace BeautySalonBooking.Domain.RequestAggregate.Entities;

public class ServiceProviderBranchRequestService : AuditableEntity<long>
{
    public long BranchRequestId { get; private set; }

    public ServiceProviderBranchRequest BranchRequest { get; private set; }
        = null!;

    public long BranchServiceId { get; private set; }

    public BranchService BranchService { get; private set; }
        = null!;

    private ServiceProviderBranchRequestService()
    {
    }

    public ServiceProviderBranchRequestService(long branchServiceId)
    {
        if (branchServiceId <= 0)
            throw new ArgumentOutOfRangeException(nameof(branchServiceId));

        BranchServiceId = branchServiceId;
    }

    public void SetBranchRequest(ServiceProviderBranchRequest branchRequest)
    {
        ArgumentNullException.ThrowIfNull(branchRequest);

        BranchRequest = branchRequest;

        if (branchRequest.Id > 0)
            BranchRequestId = branchRequest.Id;
    }
}
