using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.ViewModels;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Views;

public partial class RegistrationWizardPage : ContentPage
{
    private readonly RegistrationWizardViewModel _viewModel;

    public RegistrationWizardPage(RegistrationWizardViewModel vm)
    {
        InitializeComponent();

        _viewModel = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.InitializeSpecialtiesAsync();
    }
}