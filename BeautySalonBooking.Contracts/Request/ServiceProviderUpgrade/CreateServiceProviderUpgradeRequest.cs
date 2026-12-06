
using System.ComponentModel.DataAnnotations;

namespace BeautySalonBooking.Contracts.Request.ServiceProviderUpgrade;

public class CreateServiceProviderUpgradeRequest
{
    public string DisplayName { get; set; } = null!;

    public string? Biography { get; set; }

    public int? ExperienceYears { get; set; }

    public string? Instagram { get; set; }

    public string? Website { get; set; }

    public string? AdditionalInfo { get; set; }

    public List<int> SkillCategoryIds { get; set; } = [];

    public ServiceProviderFileUploadRequest? ProfilePhoto { get; set; }

    public List<ServiceProviderFileUploadRequest> Certificates { get; set; } = [];

    public List<ServiceProviderBranchSelectionRequest> Branches { get; set; } = [];
}
