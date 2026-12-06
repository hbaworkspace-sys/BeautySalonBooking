using System.Collections.ObjectModel;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

public class BranchServiceSelectionModel
{
    public ObservableCollection<long> SelectedBranchServiceIds { get; } = new();
}