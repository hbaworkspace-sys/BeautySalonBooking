
using BeautySalonBooking.Maui.Components.Popups;
using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.ViewModels;

public partial class RegistrationWizardViewModel
{
    #region Submission


    private async Task SubmitAsync()
    {
        if (IsBusy || !IsLastStep)
            return;

        if (!HasAcceptedTerms)
        {
            ValidationMessage =
                "برای ثبت درخواست، ابتدا باید قوانین را تأیید کنید.";

            return;
        }

        try
        {
            IsBusy = true;
            ValidationMessage = null;

            var confirmed =
                await ShowFinalSubmissionConfirmationAsync();

            if (!confirmed)
                return;

            // TODO:
            // ارسال اطلاعات ثبت‌نام به API
            // و دریافت پاسخ واقعی سرور

            var result = new RegistrationResultModel
            {
                Status = RegistrationStatus.Submitted,

                UpgradeType = SelectedUpgradeType!.Value,

                SubmittedAt = DateTime.Now,

                TrackingCode = string.Empty,

                Title = "درخواست ثبت شد",

                Description =
                    "درخواست شما با موفقیت ثبت شده است."
            };

            await _navigationService
                .GoToRegistrationResultAsync(result);
        }
        catch (Exception ex)
        {
            ValidationMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task<bool> ShowFinalSubmissionConfirmationAsync()
    {
        var options = new ConfirmationPopupOptions
        {
            Title = "آماده ارسال درخواست هستید؟",

            Description =
                "اطلاعات و مدارک شما برای بررسی نهایی ارسال می‌شوند. " +
                "لطفاً پیش از ادامه از صحت اطلاعات اطمینان حاصل کنید.",

            Icon = "verified_user",

            IconColor = "#76534B",

            IconBackgroundColor = "#F7F0ED",

            ShowInfo = true,

            InfoIcon = "schedule",

            InfoTitle = "زمان بررسی درخواست",

            InfoDescription =
                "بررسی اطلاعات معمولاً ۱ تا ۳ روز کاری زمان می‌برد.",

            ConfirmText = "ارسال درخواست",

            CancelText = "بازگشت و بازبینی",

            ConfirmColor = "#76534B"
        };

        return await _confirmationPopupService.ShowAsync(options);
    }

    private Task NavigateToRegistrationResultAsync()
    {
        // این بخش را با NavigationService واقعی پروژه تکمیل می‌کنیم.
        return Task.CompletedTask;
    }

    #endregion
}
