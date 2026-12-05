namespace BeautySalonBooking.Contracts.Request.Dtos;

public class OrganizationUpgradeStatusDto
{
    public bool HasOrganization { get; set; }

    public bool HasRequest { get; set; }

    public long? RequestId { get; set; }

    public string? TrackingCode { get; set; }

    public string? Status { get; set; }

    public DateTime? SubmittedAt { get; set; }

    public string? ReviewDescription { get; set; }
}