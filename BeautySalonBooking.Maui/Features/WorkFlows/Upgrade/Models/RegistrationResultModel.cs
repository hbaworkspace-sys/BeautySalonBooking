using BeautySalonBooking.Maui.Common.Enums;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

public enum RegistrationStatus
{
    Submitted,
    Pending,
    Approved,
    Rejected
}

public class RegistrationResultModel
{
    public RegistrationStatus Status { get; set; } =
        RegistrationStatus.Pending;

    public string TrackingCode { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string? RejectionReason { get; set; }

    public DateTime SubmittedAt { get; set; } = DateTime.Now;

    public UpgradeType UpgradeType { get; set; }
}