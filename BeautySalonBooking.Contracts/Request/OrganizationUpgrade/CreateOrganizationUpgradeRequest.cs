using System.ComponentModel.DataAnnotations;

namespace BeautySalonBooking.Contracts.Request.OrganizationUpgrade;

public class CreateOrganizationUpgradeRequest
{
    [Required]
    public OrganizationUpgradePersonalInformationRequest PersonalInformation { get; set; } = null!;

    [Required]
    public OrganizationUpgradeOrganizationInformationRequest OrganizationInformation { get; set; } = null!;

    [Required]
    public OrganizationUpgradeBranchInformationRequest MainBranchInformation { get; set; } = null!;

    [Required]
    public OrganizationUpgradeLocationRequest Location { get; set; } = null!;

    public OrganizationLogoUploadRequest? Logo { get; set; }

    public List<RequestDocumentUploadRequest> Documents { get; set; } = [];
}