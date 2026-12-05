
using BeautySalonBooking.Maui.Common.Enums;
using BeautySalonBooking.Maui.Common.Interfaces;
using BeautySalonBooking.Maui.Features.Request.Services;
using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;
using BeautySalonBooking.Contracts.Request.Dtos;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.ViewModels;

public partial class UpgradeAccountViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;
    private readonly IRequestApiService _requestApiService;

    public UpgradeAccountViewModel(
        INavigationService navigationService,
        IRequestApiService requestApiService)
    {
        _navigationService = navigationService;
        _requestApiService = requestApiService;
    }

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private bool hasOrganization;

    [ObservableProperty]
    private bool hasRequest;

    [ObservableProperty]
    private string organizationButtonText = "ثبت سالن من";

    [ObservableProperty]
    private string? errorMessage;

    private OrganizationUpgradeStatusDto? _status;

    public bool CanSelectOrganization =>
        !IsLoading && !HasOrganization;

    public double OrganizationCardOpacity =>
        HasOrganization ? 0.5 : 1;

    partial void OnIsLoadingChanged(bool value)
    {
        OnPropertyChanged(nameof(CanSelectOrganization));
    }

    partial void OnHasOrganizationChanged(bool value)
    {
        OnPropertyChanged(nameof(CanSelectOrganization));
        OnPropertyChanged(nameof(OrganizationCardOpacity));
    }

    public async Task InitializeAsync()
    {
        await LoadOrganizationStatusAsync();
    }

    private async Task LoadOrganizationStatusAsync()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;

            var response = await _requestApiService
                .GetOrganizationUpgradeStatusAsync();

            if (!response.IsSuccess || response.Payload is null)
            {
                ErrorMessage = response.Message;
                return;
            }

            _status = response.Payload;

            HasOrganization = _status.HasOrganization;
            HasRequest = _status.HasRequest;

            OrganizationButtonText = HasRequest
                ? "مشاهده وضعیت درخواست"
                : "ثبت سالن من";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private Task GoBackAsync()
    {
        return _navigationService.GoBackAsync();
    }

    [RelayCommand]
    private async Task SelectRoleAsync(UpgradeType type)
    {
        // مسیر متخصص زیبایی فعلاً مانند قبل باقی می‌ماند.
        if (type != UpgradeType.UpgradeToOrganizationManager)
        {
            await _navigationService.GoToRegistrationWizardAsync(type);
            return;
        }

        // قبل از ورود، وضعیت را مجدداً از سرور می‌گیریم.
        await LoadOrganizationStatusAsync();

        if (!string.IsNullOrWhiteSpace(ErrorMessage) || _status is null)
            return;

        if (HasOrganization)
            return;

        if (HasRequest)
        {
            var result = new RegistrationResultModel
            {
                UpgradeType = UpgradeType.UpgradeToOrganizationManager,
                TrackingCode = _status.TrackingCode ?? string.Empty,
                SubmittedAt = _status.SubmittedAt ?? DateTime.Now,
                RejectionReason = _status.ReviewDescription,
                Status = MapStatus(_status.Status)
            };

            await _navigationService
                .GoToRegistrationResultAsync(result);

            return;
        }

        await _navigationService.GoToRegistrationWizardAsync(type);
    }

    private static RegistrationStatus MapStatus(string? status)
    {
        return status switch
        {
            "Submitted" =>
                RegistrationStatus.Submitted,

            "PendingReview" or "UnderReview" =>
                RegistrationStatus.Pending,

            "NeedsCorrection" or "Rejected" =>
                RegistrationStatus.Rejected,

            "Approved" =>
                RegistrationStatus.Approved,

            _ =>
                RegistrationStatus.Submitted
        };
    }
}
