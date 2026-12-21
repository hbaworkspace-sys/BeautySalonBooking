namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Beautician;

public class BeauticianProfileModel
{
    public string FullName { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string ProfessionalTitle { get; set; } = string.Empty;

    public string Biography { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public int ExperienceYears { get; set; }

    public int ActiveBranchCount { get; set; }

    public int SkillCount { get; set; }
}
