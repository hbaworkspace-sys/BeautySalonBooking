
using BeautySalonBooking.Domain.Base.Entities;
using BeautySalonBooking.Domain.CategoryAggregate.Entities;
using BeautySalonBooking.Domain.RequestAggregate.Enums;

namespace BeautySalonBooking.Domain.RequestAggregate.Entities;

public class ServiceProviderRequestSkill : AuditableEntity<long>
{
    public long ServiceProviderRequestDetailId { get; private set; }

    public ServiceProviderRequestDetail RequestDetail { get; private set; } = null!;

    public int CategoryId { get; private set; }

    public Category Category { get; private set; } = null!;


    public RequestItemReviewStatus ReviewStatus { get; private set; }
        = RequestItemReviewStatus.Pending;

    public long? ReviewedByUserId { get; private set; }

    public DateTime? ReviewedAt { get; private set; }

    public string? ReviewDescription { get; private set; }

    public void Approve(long reviewerUserId, string? description = null)
    {
        if (reviewerUserId <= 0)
            throw new ArgumentOutOfRangeException(nameof(reviewerUserId));

        ReviewStatus = RequestItemReviewStatus.Approved;
        ReviewedByUserId = reviewerUserId;
        ReviewedAt = DateTime.UtcNow;
        ReviewDescription = description;
    }

    public void Reject(long reviewerUserId, string? description = null)
    {
        if (reviewerUserId <= 0)
            throw new ArgumentOutOfRangeException(nameof(reviewerUserId));

        ReviewStatus = RequestItemReviewStatus.Rejected;
        ReviewedByUserId = reviewerUserId;
        ReviewedAt = DateTime.UtcNow;
        ReviewDescription = description;
    }

    private ServiceProviderRequestSkill()
    {
    }

    public ServiceProviderRequestSkill(
        ServiceProviderRequestDetail requestDetail,
        int categoryId)
    {
        ArgumentNullException.ThrowIfNull(requestDetail);

        if (categoryId <= 0)
            throw new ArgumentOutOfRangeException(nameof(categoryId));

        RequestDetail = requestDetail;
        CategoryId = categoryId;
    }

    public ServiceProviderRequestSkill(int categoryId)
    {
        if (categoryId <= 0)
            throw new ArgumentOutOfRangeException(nameof(categoryId));

        CategoryId = categoryId;
    }

    public void SetRequestDetailId(long requestDetailId)
    {
        if (requestDetailId <= 0)
            throw new ArgumentOutOfRangeException(nameof(requestDetailId));

        ServiceProviderRequestDetailId = requestDetailId;
    }
}
