using System.ComponentModel.DataAnnotations;

namespace BeautySalonBooking.Contracts.Request.OrganizationUpgrade;

public class OrganizationUpgradeBranchInformationRequest
{
    public string BranchName { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string? AdditionalInformation { get; set; }
}