
using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;
using CommunityToolkit.Mvvm.Input;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.ViewModels;

public partial class RegistrationWizardViewModel
{
    #region Navigation Commands

    [RelayCommand]
    private async Task ContinueAsync()
    {
        if (IsBusy || _steps.Count == 0)
            return;

        ValidationMessage = null;

        if (!ValidateCurrentStep())
            return;

        if (IsLastStep)
        {
            await SubmitAsync();
            return;
        }

        CurrentStepIndex++;
    }

    [RelayCommand]
    private Task PreviousStepAsync()
    {
        if (IsBusy || !CanGoBack)
            return Task.CompletedTask;

        ValidationMessage = null;
        CurrentStepIndex--;

        return Task.CompletedTask;
    }

    [RelayCommand]
    private Task GoBackAsync()
    {
        return _navigationService.GoBackAsync();
    }

    #endregion

    #region Working Days

    [RelayCommand]
    private void ToggleWorkingDay(WorkingDayOptionModel? workingDay)
    {
        if (workingDay is null)
            return;

        workingDay.IsSelected = !workingDay.IsSelected;
    }

    #endregion
}
