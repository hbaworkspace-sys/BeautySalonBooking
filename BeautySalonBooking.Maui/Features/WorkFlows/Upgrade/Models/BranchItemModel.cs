using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

public partial class BranchItemModel : ObservableObject
{
    public long Id { get; set; }

    public long OrganizationId { get; set; }

    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private string? address;

    [ObservableProperty]
    private bool isSelected;

    [ObservableProperty]
    private bool isExpanded;

    [ObservableProperty]
    private BranchExpertiseSelectionModel expertiseSelection = new();
}
