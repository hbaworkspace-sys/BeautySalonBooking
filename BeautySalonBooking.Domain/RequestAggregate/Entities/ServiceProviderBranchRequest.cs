
using BeautySalonBooking.Domain.Base.Entities;
using BeautySalonBooking.Domain.BranchAggregate.Entities;
using BeautySalonBooking.Domain.Identity.UserAggregate.Entities;
using BeautySalonBooking.Domain.RequestAggregate.Enums;

namespace BeautySalonBooking.Domain.RequestAggregate.Entities;

public class ServiceProviderBranchRequest : AuditableEntity<long>
{
    public long RequestId { get; private set; }
    public Request Request { get; private set; } = null!;

    public long BranchId { get; private set; }
    public Branch Branch { get; private set; } = null!;

    public ServiceProviderBranchRequestStatus Status { get; private set; }
        = ServiceProviderBranchRequestStatus.Pending;

    public long? ReviewedByUserId { get; private set; }
    public User? Reviewer { get; private set; }

    public DateTime? ReviewedAt { get; private set; }
    public string? ReviewDescription { get; private set; }

    private readonly List<ServiceProviderBranchRequestService> _services = new();
    public IReadOnlyCollection<ServiceProviderBranchRequestService> Services => _services;

    private ServiceProviderBranchRequest()
    {
    }

    public ServiceProviderBranchRequest(long requestId, long branchId)
    {
        if (requestId <= 0)
            throw new ArgumentOutOfRangeException(nameof(requestId));

        if (branchId <= 0)
            throw new ArgumentOutOfRangeException(nameof(branchId));

        RequestId = requestId;
        BranchId = branchId;
        Status = ServiceProviderBranchRequestStatus.Pending;
    }

    public void AddService(ServiceProviderBranchRequestService service)
    {
        ArgumentNullException.ThrowIfNull(service);

        if (_services.Any(x => x.BranchServiceId == service.BranchServiceId))
            return;

        service.SetBranchRequest(this);
        _services.Add(service);
    }
    public ServiceProviderBranchRequest(long branchId)
    {
        if (branchId <= 0)
            throw new ArgumentOutOfRangeException(nameof(branchId));

        BranchId = branchId;
        Status = ServiceProviderBranchRequestStatus.Pending;
    }
    public void Approve(long reviewerUserId, string? description = null)
    {
        EnsurePending();

        Status = ServiceProviderBranchRequestStatus.Approved;
        ReviewedByUserId = reviewerUserId;
        ReviewedAt = DateTime.UtcNow;
        ReviewDescription = description;
    }

    public void Reject(long reviewerUserId, string? description = null)
    {
        EnsurePending();

        Status = ServiceProviderBranchRequestStatus.Rejected;
        ReviewedByUserId = reviewerUserId;
        ReviewedAt = DateTime.UtcNow;
        ReviewDescription = description;
    }

    public void Cancel()
    {
        EnsurePending();
        Status = ServiceProviderBranchRequestStatus.Cancelled;
    }

    private void EnsurePending()
    {
        if (Status != ServiceProviderBranchRequestStatus.Pending)
            throw new InvalidOperationException(
                "این درخواست قبلاً بررسی شده است.");
    }
    public void SetRequest(Request request)
    {
        ArgumentNullException.ThrowIfNull(request);

        Request = request;

        if (request.Id > 0)
            RequestId = request.Id;
    }
}
