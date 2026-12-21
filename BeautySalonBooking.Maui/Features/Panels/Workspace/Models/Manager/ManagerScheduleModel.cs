
namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Manager;

public class ManagerScheduleModel
{
    public string BranchTitle { get; set; } = string.Empty;
    public string DayTitle { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public bool IsWorkingDay { get; set; }

    public string StatusTitle => IsWorkingDay ? "فعال" : "تعطیل";
    public string TimeDisplay => IsWorkingDay
        ? $"{StartTime} تا {EndTime}"
        : "تعطیل";
}
