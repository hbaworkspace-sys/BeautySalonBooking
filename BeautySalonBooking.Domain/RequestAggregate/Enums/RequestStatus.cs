namespace BeautySalonBooking.Domain.RequestAggregate.Enums;

public enum RequestStatus
{
    Draft = 1,
    Submitted = 2,
    PendingReview = 3,
    UnderReview = 4,
    NeedsCorrection = 5,
    Approved = 6,
    Rejected = 7,
    Cancelled = 8
}