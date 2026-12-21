
using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Features.Panels.Models;

public partial class PanelMenuItem : ObservableObject
{
    public string Key { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    [ObservableProperty]
    private bool isSelected;
}
