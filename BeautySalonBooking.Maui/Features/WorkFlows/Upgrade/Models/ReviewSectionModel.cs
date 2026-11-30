
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

public partial class ReviewSectionModel : ObservableObject
{
    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private string iconText = string.Empty;

    [ObservableProperty]
    private string editKey = string.Empty;

    [ObservableProperty]
    private bool isVisible = true;

    public ObservableCollection<ReviewInfoRowModel> Rows { get; } = [];
}
