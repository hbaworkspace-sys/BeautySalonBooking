using System.Collections.ObjectModel;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

public class BranchExpertiseSelectionModel
{
    public ObservableCollection<int> ExpertiseIds { get; } = new();
}