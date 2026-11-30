using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.ViewModels;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Views;

public partial class UpgradeAccountPage : ContentPage
{
    public UpgradeAccountPage(
        UpgradeAccountViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}