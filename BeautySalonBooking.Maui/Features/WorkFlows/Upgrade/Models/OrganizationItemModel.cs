using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

public partial class OrganizationItemModel : ObservableObject
{
    public long Id { get; set; }

    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private string? description;

    [ObservableProperty]
    private string? address;

    [ObservableProperty]
    private string? logo;

    [ObservableProperty]
    private bool isExpanded;

    [ObservableProperty]
    private bool areBranchesLoaded;

    [ObservableProperty]
    private bool isLoadingBranches;

    [ObservableProperty]
    private bool isSelected;
    public ObservableCollection<BranchItemModel> Branches { get; } = new();
}
