using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.ViewModels;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Views;

public partial class RegistrationWizardPage : ContentPage
{
    public RegistrationWizardPage(RegistrationWizardViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}