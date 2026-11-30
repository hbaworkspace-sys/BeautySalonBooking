using BeautySalonBooking.Contracts.Common.Attributes;

namespace BeautySalonBooking.Contracts.Common.Enums;

public enum DocumentStatus
{
    [PersianTitle("بارگذاری نشده")]
    NotUploaded = 1,

    [PersianTitle("بارگذاری شده")]
    Uploaded = 2,

    [PersianTitle("در انتظار بررسی")]
    PendingReview = 3,

    [PersianTitle("در حال بررسی")]
    UnderReview = 4,

    [PersianTitle("تأیید شده")]
    Approved = 5,

    [PersianTitle("رد شده")]
    Rejected = 6,

    [PersianTitle("نیازمند بارگذاری مجدد")]
    RequiresReupload = 7
}
