using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

public partial class WorkingDayOptionModel : ObservableObject
{
    public DayOfWeek Day { get; set; }

    public string Title { get; set; } = string.Empty;

    [ObservableProperty]
    private bool isSelected;
}