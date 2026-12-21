using BeautySalonBooking.Maui.Features.Panels.RoleSelection.ViewModels;

namespace BeautySalonBooking.Maui.Features.Panels.RoleSelection.Views;

public partial class RoleSelectionPage : ContentPage
{
    public RoleSelectionPage(RoleSelectionViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}