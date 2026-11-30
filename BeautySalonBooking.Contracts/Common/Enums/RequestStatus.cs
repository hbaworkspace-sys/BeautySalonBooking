using BeautySalonBooking.Contracts.Common.Attributes;

namespace BeautySalonBooking.Contracts.Common.Enums;

public enum RequestStatus
{
    [PersianTitle("پیش‌نویس")]
    Draft = 1,

    [PersianTitle("ثبت شده")]
    Submitted = 2,

    [PersianTitle("در انتظار بررسی")]
    PendingReview = 3,

    [PersianTitle("در حال بررسی")]
    UnderReview = 4,

    [PersianTitle("نیازمند اصلاح")]
    NeedsCorrection = 5,

    [PersianTitle("تأیید شده")]
    Approved = 6,

    [PersianTitle("رد شده")]
    Rejected = 7,

    [PersianTitle("لغو شده")]
    Cancelled = 8
}