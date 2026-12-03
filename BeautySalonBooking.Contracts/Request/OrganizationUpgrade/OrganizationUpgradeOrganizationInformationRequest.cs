using BeautySalonBooking.Contracts.Branch.BranchService.Enums;
using System.ComponentModel.DataAnnotations;

namespace BeautySalonBooking.Contracts.Request.OrganizationUpgrade;

public class OrganizationUpgradeOrganizationInformationRequest
{
    public string Title { get; set; } = null!;

    public OrganizationType Type { get; set; }

    public string LicenseNumber { get; set; } = null!;

    public string? Description { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Instagram { get; set; }
}