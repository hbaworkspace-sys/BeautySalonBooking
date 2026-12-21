
using BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Sections;

public partial class SettingsView : ContentView
{
    public SettingsView(
        SettingsViewModel viewModel,
        bool isOwner)
    {
        InitializeComponent();

        viewModel.Initialize(isOwner);
        BindingContext = viewModel;
    }
}
