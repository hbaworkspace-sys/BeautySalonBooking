namespace BeautySalonBooking.Contracts.Request.ServiceProviderUpgrade;

public class ServiceProviderUpgradeStatusDto
{
    public bool HasProfile { get; set; }

    public bool HasRequest { get; set; }

    public long? RequestId { get; set; }

    public string? TrackingCode { get; set; }

    public string? Status { get; set; }

    public DateTime? SubmittedAt { get; set; }

    public string? ReviewDescription { get; set; }
}