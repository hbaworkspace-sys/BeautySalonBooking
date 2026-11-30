using BeautySalonBooking.Maui.Common.Interfaces;
using BeautySalonBooking.Maui.Common.Enums;
using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Graphics;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.ViewModels;

public partial class UpgradeResultViewModel : ObservableObject, IQueryAttributable
{
    private readonly INavigationService _navigationService;

    public UpgradeResultViewModel(
        INavigationService navigationService)
    {
        _navigationService = navigationService;
    }

    [ObservableProperty]
    private RegistrationResultModel? result;

    #region Status

    public bool IsPending =>
        Result?.Status is RegistrationStatus.Submitted
            or RegistrationStatus.Pending;

    public bool IsSubmitted =>
        Result?.Status == RegistrationStatus.Submitted;

    public bool IsApproved =>
        Result?.Status == RegistrationStatus.Approved;

    public bool IsRejected =>
        Result?.Status == RegistrationStatus.Rejected;

    public string StatusLabel =>
        Result?.Status switch
        {
            RegistrationStatus.Submitted => "ارسال‌شده",
            RegistrationStatus.Pending => "در انتظار بررسی",
            RegistrationStatus.Approved => "تأییدشده",
            RegistrationStatus.Rejected => "ردشده",
            _ => "نامشخص"
        };

    public string StatusIcon =>
        Result?.Status switch
        {
            RegistrationStatus.Submitted => "task_alt",
            RegistrationStatus.Pending => "hourglass_top",
            RegistrationStatus.Approved => "verified",
            RegistrationStatus.Rejected => "error",
            _ => "info"
        };

    public Color StatusColor =>
        Result?.Status switch
        {
            RegistrationStatus.Submitted =>
                Color.FromArgb("#2D986B"),

            RegistrationStatus.Pending =>
                Color.FromArgb("#D69A35"),

            RegistrationStatus.Approved =>
                Color.FromArgb("#76534B"),

            RegistrationStatus.Rejected =>
                Color.FromArgb("#D9534F"),

            _ => Color.FromArgb("#827770")
        };

    public Color StatusSoftColor =>
        Result?.Status switch
        {
            RegistrationStatus.Submitted =>
                Color.FromArgb("#E7F5EE"),

            RegistrationStatus.Pending =>
                Color.FromArgb("#FFF3DF"),

            RegistrationStatus.Approved =>
                Color.FromArgb("#F3F0ED"),

            RegistrationStatus.Rejected =>
                Color.FromArgb("#FCEFED"),

            _ => Color.FromArgb("#F3F0ED")
        };

    #endregion

    #region Content

    public string Title =>
        Result?.Status switch
        {
            RegistrationStatus.Submitted =>
                "درخواست شما ثبت شد",

            RegistrationStatus.Pending =>
                "درخواست شما در حال بررسی است",

            RegistrationStatus.Approved =>
                "درخواست شما تأیید شد",

            RegistrationStatus.Rejected =>
                "درخواست شما تأیید نشد",

            _ => "وضعیت درخواست"
        };

    public string Description =>
        Result?.Status switch
        {
            RegistrationStatus.Submitted =>
                "درخواست ارتقای حساب شما با موفقیت ثبت شده است. " +
                "اطلاعات و مدارک شما برای بررسی ارسال می‌شوند.",

            RegistrationStatus.Pending =>
                "اطلاعات و مدارک شما توسط کارشناسان در حال بررسی است. " +
                "پس از مشخص شدن نتیجه، وضعیت درخواست به‌روزرسانی خواهد شد.",

            RegistrationStatus.Approved =>
                "درخواست شما تأیید شده است. " +
                "اکنون می‌توانید از امکانات حساب حرفه‌ای خود استفاده کنید.",

            RegistrationStatus.Rejected =>
                "درخواست شما نیازمند اصلاح است. " +
                "لطفاً علت عدم تأیید را بررسی کرده و اطلاعات لازم را اصلاح کنید.",

            _ => string.Empty
        };

    public string RequestTypeTitle =>
        Result?.UpgradeType switch
        {
            UpgradeType.UpgradeToOrganizationManager =>
                "ارتقا به مدیر سالن",

            UpgradeType.UpgradeToServiceProvider =>
                "ارتقا به متخصص زیبایی",

            _ => "ارتقای حساب"
        };

    public string SubmittedDate =>
        Result?.SubmittedAt.ToString("yyyy/MM/dd") ?? "-";

    public string SubmittedTimeText =>
        Result is null
            ? string.Empty
            : $"تاریخ ثبت: {Result.SubmittedAt:yyyy/MM/dd}";

    public string TrackingCode =>
        string.IsNullOrWhiteSpace(Result?.TrackingCode)
            ? "در انتظار تخصیص"
            : Result.TrackingCode;

    public string RejectionReason =>
        string.IsNullOrWhiteSpace(Result?.RejectionReason)
            ? "دلیل مشخصی برای رد درخواست ثبت نشده است."
            : Result.RejectionReason;

    public string ApprovedDescription =>
        Result?.UpgradeType switch
        {
            UpgradeType.UpgradeToOrganizationManager =>
                "مدیریت سالن، شعبه‌ها، خدمات، تیم و نوبت‌ها اکنون در دسترس شما قرار دارد.",

            UpgradeType.UpgradeToServiceProvider =>
                "مدیریت تخصص‌ها، نمونه‌کارها، خدمات و نوبت‌های حرفه‌ای اکنون در دسترس شما قرار دارد.",

            _ =>
                "امکانات حساب حرفه‌ای شما فعال شده‌اند."
        };

    #endregion

    #region Timeline

    public string ReviewStepDescription =>
        Result?.Status switch
        {
            RegistrationStatus.Submitted =>
                "درخواست شما در صف بررسی قرار گرفته است.",

            RegistrationStatus.Pending =>
                "کارشناسان در حال بررسی اطلاعات و مدارک شما هستند.",

            _ => string.Empty
        };

    public string ReviewStepIcon =>
        Result?.Status switch
        {
            RegistrationStatus.Submitted => "•",
            RegistrationStatus.Pending => "…",
            _ => string.Empty
        };

    public Color ReviewStepColor =>
        Result?.Status switch
        {
            RegistrationStatus.Submitted =>
                Color.FromArgb("#827770"),

            RegistrationStatus.Pending =>
                Color.FromArgb("#D69A35"),

            _ => Color.FromArgb("#827770")
        };

    public Color ReviewStepSoftColor =>
        Result?.Status switch
        {
            RegistrationStatus.Submitted =>
                Color.FromArgb("#F3F0ED"),

            RegistrationStatus.Pending =>
                Color.FromArgb("#FFF3DF"),

            _ => Color.FromArgb("#F3F0ED")
        };

    #endregion

    #region Actions

    public string PrimaryActionText =>
        Result?.Status switch
        {
            RegistrationStatus.Submitted =>
                "بازگشت به پروفایل",

            RegistrationStatus.Pending =>
                "بازگشت به پروفایل",

            RegistrationStatus.Approved =>
                "ادامه به حساب حرفه‌ای",

            RegistrationStatus.Rejected =>
                "اصلاح اطلاعات و ارسال مجدد",

            _ => "بازگشت"
        };

    [RelayCommand]
    private async Task PrimaryActionAsync()
    {
        if (Result is null)
            return;

        switch (Result.Status)
        {
            case RegistrationStatus.Submitted:
            case RegistrationStatus.Pending:
                await GoToProfileAsync();
                break;

            case RegistrationStatus.Approved:
                await GoToProfileAsync();
                break;

            case RegistrationStatus.Rejected:
                await _navigationService
                    .GoToRegistrationWizardAsync(Result.UpgradeType);
                break;
        }
    }

    [RelayCommand]
    private Task GoBackAsync()
    {
        return _navigationService.GoBackAsync();
    }

    [RelayCommand]
    private Task GoToProfileAsync()
    {
        return _navigationService.GoBackAsync();
    }

    [RelayCommand]
    private void PreviewStatus(RegistrationStatus status)
    {
        if (Result is null)
            return;

        Result.Status = status;

        OnPropertyChanged(nameof(IsPending));
        OnPropertyChanged(nameof(IsSubmitted));
        OnPropertyChanged(nameof(IsApproved));
        OnPropertyChanged(nameof(IsRejected));

        OnPropertyChanged(nameof(StatusLabel));
        OnPropertyChanged(nameof(StatusIcon));
        OnPropertyChanged(nameof(StatusColor));
        OnPropertyChanged(nameof(StatusSoftColor));

        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(Description));

        OnPropertyChanged(nameof(ReviewStepDescription));
        OnPropertyChanged(nameof(ReviewStepIcon));
        OnPropertyChanged(nameof(ReviewStepColor));
        OnPropertyChanged(nameof(ReviewStepSoftColor));

        OnPropertyChanged(nameof(ApprovedDescription));
        OnPropertyChanged(nameof(RejectionReason));
        OnPropertyChanged(nameof(PrimaryActionText));
    }

    #endregion

    #region Navigation Parameters

    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        if (query.TryGetValue("RegistrationResult", out var value)
            && value is RegistrationResultModel model)
        {
            Result = model;
        }
    }

    partial void OnResultChanged(RegistrationResultModel? value)
    {
        OnPropertyChanged(nameof(IsPending));
        OnPropertyChanged(nameof(IsSubmitted));
        OnPropertyChanged(nameof(IsApproved));
        OnPropertyChanged(nameof(IsRejected));

        OnPropertyChanged(nameof(StatusLabel));
        OnPropertyChanged(nameof(StatusIcon));
        OnPropertyChanged(nameof(StatusColor));
        OnPropertyChanged(nameof(StatusSoftColor));

        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(Description));

        OnPropertyChanged(nameof(RequestTypeTitle));
        OnPropertyChanged(nameof(SubmittedDate));
        OnPropertyChanged(nameof(SubmittedTimeText));
        OnPropertyChanged(nameof(TrackingCode));

        OnPropertyChanged(nameof(RejectionReason));
        OnPropertyChanged(nameof(ApprovedDescription));

        OnPropertyChanged(nameof(ReviewStepDescription));
        OnPropertyChanged(nameof(ReviewStepIcon));
        OnPropertyChanged(nameof(ReviewStepColor));
        OnPropertyChanged(nameof(ReviewStepSoftColor));

        OnPropertyChanged(nameof(PrimaryActionText));
    }

    #endregion
}
