using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

public partial class BranchServiceItemModel : ObservableObject
{
    public long Id { get; set; }

    public long BranchId { get; set; }

    [ObservableProperty]
    private string serviceTitle = string.Empty;

    [ObservableProperty]
    private decimal price;

    [ObservableProperty]
    private TimeSpan duration;

    [ObservableProperty]
    private string? description;

    [ObservableProperty]
    private bool isSelected;
}