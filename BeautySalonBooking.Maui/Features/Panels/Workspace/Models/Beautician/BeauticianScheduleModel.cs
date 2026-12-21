
namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Beautician;

public sealed class BeauticianScheduleModel
{
    public DayOfWeek DayOfWeek { get; init; }

    public string DayTitle => DayOfWeek switch
    {
        DayOfWeek.Saturday => "شنبه",
        DayOfWeek.Sunday => "یکشنبه",
        DayOfWeek.Monday => "دوشنبه",
        DayOfWeek.Tuesday => "سه‌شنبه",
        DayOfWeek.Wednesday => "چهارشنبه",
        DayOfWeek.Thursday => "پنجشنبه",
        DayOfWeek.Friday => "جمعه",
        _ => string.Empty
    };

    public string BranchTitle { get; init; } = string.Empty;
    public TimeOnly StartTime { get; init; }
    public TimeOnly EndTime { get; init; }
    public bool IsToday { get; init; }
}
