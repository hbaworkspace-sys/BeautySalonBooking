
using BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Sections;

public partial class DashboardView : ContentView
{
    public DashboardView(bool isOwner)
    {
        InitializeComponent();

        BindingContext = new DashboardViewModel(isOwner);
    }
}
