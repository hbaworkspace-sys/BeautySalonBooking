using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

public partial class WorkLocationsModel : ObservableObject
{
    public ObservableCollection<OrganizationItemModel> Organizations { get; } = [];

    public ObservableCollection<OrganizationItemModel> SelectedOrganizations { get; } = [];

    public ObservableCollection<BranchItemModel> SelectedBranches { get; } = [];

    [ObservableProperty]
    private OrganizationItemModel? expandedOrganization;

    [ObservableProperty]
    private string? searchText;

    [ObservableProperty]
    private bool isSearching;

    [ObservableProperty]
    private bool hasMoreOrganizations;

    [ObservableProperty]
    private bool hasSearched;

    [ObservableProperty]
    private int currentPage;

    [ObservableProperty]
    private int selectedOrganizationCount;

    [ObservableProperty]
    private int selectedBranchCount;

    [ObservableProperty]
    private bool hasSelectedOrganizations;

    [ObservableProperty]
    private bool hasSelectedBranches;

    public WorkLocationsModel()
    {
        SelectedOrganizations.CollectionChanged += (_, _) =>
        {
            SelectedOrganizationCount = SelectedOrganizations.Count;
            HasSelectedOrganizations = SelectedOrganizations.Count > 0;
        };

        SelectedBranches.CollectionChanged += (_, _) =>
        {
            SelectedBranchCount = SelectedBranches.Count;
            HasSelectedBranches = SelectedBranches.Count > 0;
        };
    }
}