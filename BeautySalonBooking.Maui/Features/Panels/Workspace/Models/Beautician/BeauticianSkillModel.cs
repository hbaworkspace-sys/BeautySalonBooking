namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Beautician;

public class BeauticianSkillModel
{
    public long Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string CategoryTitle { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public string StatusTitle => IsActive ? "فعال" : "غیرفعال";
}
