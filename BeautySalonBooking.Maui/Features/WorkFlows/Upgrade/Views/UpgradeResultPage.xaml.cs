using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.ViewModels;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Views;

public partial class UpgradeResultPage : ContentPage
{
    public UpgradeResultPage(UpgradeResultViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}