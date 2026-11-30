using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

public partial class MainBranchInformationModel : ObservableObject
{
    public MainBranchInformationModel()
    {
        WorkingDays =
        [
            new() { Day = DayOfWeek.Saturday, Title = "شنبه" },
            new() { Day = DayOfWeek.Sunday, Title = "یکشنبه" },
            new() { Day = DayOfWeek.Monday, Title = "دوشنبه" },
            new() { Day = DayOfWeek.Tuesday, Title = "سه‌شنبه" },
            new() { Day = DayOfWeek.Wednesday, Title = "چهارشنبه" },
            new() { Day = DayOfWeek.Thursday, Title = "پنجشنبه" },
            new() { Day = DayOfWeek.Friday, Title = "جمعه" }
        ];
    }

    #region Branch Information

    [ObservableProperty]
    private string? branchName;

    [ObservableProperty]
    private string? phoneNumber;

    [ObservableProperty]
    private string? address;

    [ObservableProperty]
    private string? additionalInformation;

    #endregion

    #region Working Schedule

    public ObservableCollection<WorkingDayOptionModel> WorkingDays { get; }

    [ObservableProperty]
    private TimeSpan openingTime = new(9, 0, 0);

    [ObservableProperty]
    private TimeSpan closingTime = new(17, 0, 0);

    #endregion
}
