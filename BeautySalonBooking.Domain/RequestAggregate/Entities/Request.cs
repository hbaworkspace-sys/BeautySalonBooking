using BeautySalonBooking.Domain.Base.Entities;
using BeautySalonBooking.Domain.Identity.UserAggregate.Entities;
using BeautySalonBooking.Domain.RequestAggregate.Enums;

namespace BeautySalonBooking.Domain.RequestAggregate.Entities;
public class Request : AuditableEntity<long>
{
    public long UserId { get; private set; }
    public User User { get; private set; } = null!;

    public int RequestTypeId { get; private set; }
    public RequestType RequestType { get; private set; } = null!;

    public string TrackingCode { get; private set; } = null!;
    public RequestStatus Status { get; private set; }
    public byte CurrentStep { get; private set; }
    public DateTime SubmittedAt { get; private set; }
    public long? ReviewedBy { get; private set; }
    public User? Reviewer { get; private set; }
    public string? ReviewDescription { get; private set; }

    public OrganizationRequestDetail? OrganizationRequestData { get; private set; }
    public ServiceProviderRequestDetail? ServiceProviderRequestDetail { get; private set; }

    private readonly List<RequestDocument> _documents = new();
    public IReadOnlyCollection<RequestDocument> Documents => _documents;

    //private readonly List<ServiceProviderRequestDetail> _serviceProviderRequestDetail = new();
    //public IReadOnlyCollection<ServiceProviderRequestDetail> ServiceProviderRequestDetails => _serviceProviderRequestDetail;

    private readonly List<RequestHistory> _histories = new();
    public IReadOnlyCollection<RequestHistory> Histories => _histories;

    private readonly List<RequestAttachment> _attachments = new();
    public IReadOnlyCollection<RequestAttachment> Attachments => _attachments;

    private readonly List<ServiceProviderBranchRequest>
    _serviceProviderBranchRequests = new();

    public IReadOnlyCollection<ServiceProviderBranchRequest>
        ServiceProviderBranchRequests => _serviceProviderBranchRequests;


    public void AddServiceProviderBranchRequest(
        ServiceProviderBranchRequest branchRequest)
    {
        ArgumentNullException.ThrowIfNull(branchRequest);

        if (_serviceProviderBranchRequests.Any(
            x => x.BranchId == branchRequest.BranchId))
        {
            throw new InvalidOperationException(
                "برای این شعبه قبلاً درخواست همکاری ثبت شده است.");
        }

        branchRequest.SetRequest(this);
        _serviceProviderBranchRequests.Add(branchRequest);
    }

    public void AddAttachment(RequestAttachment attachment)
    {
        ArgumentNullException.ThrowIfNull(attachment);

        _attachments.Add(attachment);
    }
    private Request() { }

    public Request(long userId, int requestTypeId, string trackingCode, RequestStatus status, DateTime submittedAt)
    {
        UserId = userId;
        RequestTypeId = requestTypeId;
        TrackingCode = trackingCode;
        Status = status;
        SubmittedAt = submittedAt;
        CurrentStep = 1;
    }

    public void SetServiceProviderRequestDetail(
        ServiceProviderRequestDetail detail)
    {
        ArgumentNullException.ThrowIfNull(detail);

        if (ServiceProviderRequestDetail != null)
            throw new InvalidOperationException(
                "اطلاعات متخصص قبلاً برای این درخواست ثبت شده است.");

        detail.SetRequest(this);
        ServiceProviderRequestDetail = detail;
    }

    public void SetOrganizationRequestData(OrganizationRequestDetail detail)
    {
        ArgumentNullException.ThrowIfNull(detail);
        OrganizationRequestData = detail;
    }

    public void AddDocument(RequestDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);

        if (_documents.Any(x =>
            x.RequiredDocumentId == document.RequiredDocumentId))
        {
            throw new InvalidOperationException(
                "This required document has already been added.");
        }

        _documents.Add(document);
    }
    // 👇 متد جدید برای تغییر وضعیت و اضافه کردن تاریخچه
    public void ChangeStatus(RequestStatus newStatus, long changedByUserId, RequestHistoryAction action, string? description = null)
    {
        Status = newStatus;
        var history = new RequestHistory(this, newStatus, action, changedByUserId, description);
        _histories.Add(history);
    }

    // 👇 متد برای اضافه کردن تاریخچه اولیه (هنگام ایجاد)
    public void AddInitialHistory(long changedByUserId, string? description = null)
    {
        var history = new RequestHistory(this, this.Status, RequestHistoryAction.Created, changedByUserId, description ?? "درخواست ایجاد شد.");
        _histories.Add(history);
    }



    // و برای تایید نهایی:
    public void Approve(long reviewedByUserId, string? reviewDescription = null)
    {
        Status = RequestStatus.Approved;
        ReviewedBy = reviewedByUserId;
        ReviewDescription = reviewDescription;
        var history = new RequestHistory(this, RequestStatus.Approved, RequestHistoryAction.Approved, reviewedByUserId, reviewDescription ?? "درخواست تایید شد.");
        _histories.Add(history);
    }

}