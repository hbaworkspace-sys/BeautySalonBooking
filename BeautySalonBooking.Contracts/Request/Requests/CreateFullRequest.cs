using BeautySalonBooking.Contracts.Common.Enums;
using BeautySalonBooking.Contracts.Request.OrganizationUpgrade;
using System.ComponentModel.DataAnnotations;

namespace BeautySalonBooking.Contracts.Request.Requests;
public class CreateFullRequest
{
    // 👈 UserId حذف شد، از توکن گرفته می‌شود
    public int RequestTypeId { get; set; }
    public RequestStatus InitialStatus { get; set; } // 👈 وضعیت اولیه از ورودی

    // Person Detail
    public string? Address { get; set; }
    public string? CodePosti { get; set; }
    public string? LicenseNo { get; set; }
    public string? Biography { get; set; }
    public int? ExperienceYears { get; set; }

    public List<RequestDocumentUploadRequest> Documents { get; set; } = new();
    public string? Description { get; set; } // برای تاریخچه اولیه
}