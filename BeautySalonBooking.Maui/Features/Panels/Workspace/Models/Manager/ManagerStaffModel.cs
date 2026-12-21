
namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Manager;

public class ManagerStaffModel
{
    public long BranchMemberId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string BranchTitle { get; set; } = string.Empty;
    public string RoleTitle { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public bool IsActive { get; set; }
    public string ServicesDisplay { get; set; } = string.Empty;

    public string StatusTitle => IsActive ? "همکار فعال" : "همکاری پایان‌یافته";
    public string Initials => string.IsNullOrWhiteSpace(FullName)
        ? "؟"
        : string.Concat(FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Take(2).Select(x => x[0]));
}
