using BeautySalonBooking.Contracts.Common.Attributes;
using BeautySalonBooking.Contracts.Common.Enums;
using BeautySalonBooking.Maui.Common.Enums;
using BeautySalonBooking.Maui.Common.Extensions;
using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.ViewModels;

public partial class RegistrationWizardViewModel
{
    public ObservableCollection<RequiredDocumentModel> IdentityDocuments { get; } = [];

    public ObservableCollection<RequiredDocumentModel> OrganizationDocuments { get; } = [];

    public ObservableCollection<RequiredDocumentModel> ProfessionalDocuments { get; } = [];

    public ObservableCollection<RequiredDocumentModel> BranchDocuments { get; } = [];
    [ObservableProperty]
    private bool isLoadingRequiredDocuments;

    private int? _loadedRequestTypeId;
    #region Step Definition
    private enum RegistrationStep
    {
        [PersianTitle("اطلاعات شخصی")]
        PersonalInformation,

        [PersianTitle("احراز هویت")]
        IdentityVerification,

        [PersianTitle("ثبت اطلاعات سازمان")]
        OrganizationRegistration,

        [PersianTitle("موقعیت مکانی")]
        SalonLocation,

        [PersianTitle("اطلاعات شعبه اصلی")]
        MainBranch,

        [PersianTitle("اطلاعات تخصصی")]
        ProfessionalInformation,

        [PersianTitle("خدمات و مهارت‌ها")]
        ServicesExpertise,

        [PersianTitle("محل‌های فعالیت")]
        WorkLocations,

        [PersianTitle("بازبینی نهایی")]
        FinalReview
    }

    private List<RegistrationStep> _steps = [];
    #endregion

    #region Step Initialization
    public void Initialize(UpgradeType type)
    {
        var steps = type switch
        {
            UpgradeType.UpgradeToOrganizationManager => GetOrganizationManagerSteps(),

            UpgradeType.UpgradeToServiceProvider => GetBeauticianSteps(),

            _ => null
        };

        if (steps is null)
        {
            SelectedUpgradeType = null;
            _steps.Clear();
            CurrentStepIndex = 0;

            ValidationMessage = "نوع ارتقای حساب معتبر نیست.";

            NotifyStepPropertiesChanged();
            return;
        }

        SelectedUpgradeType = type;
        _steps = steps;
        CurrentStepIndex = 0;
        ValidationMessage = null;

        NotifyStepPropertiesChanged();
        _ = LoadPersonalInformationAsync();
        _ = LoadRequiredDocumentsAsync();


    }

    private async Task LoadRequiredDocumentsAsync()
    {
        if (SelectedUpgradeType is null)
            return;

        var requestTypeId = (int)SelectedUpgradeType;

        if (_loadedRequestTypeId == requestTypeId)
            return;

        _loadedRequestTypeId = null;

        RequiredDocuments.Clear();
        IdentityDocuments.Clear();
        OrganizationDocuments.Clear();
        ProfessionalDocuments.Clear();
        BranchDocuments.Clear();

        try
        {
            IsLoadingRequiredDocuments = true;
            ValidationMessage = null;

            var response = await _requestApiService
                .GetByRequestTypeAsync(requestTypeId);

            if (!response.IsSuccess || response.Payload is null)
            {
                ValidationMessage =
                    response.Message ??
                    "دریافت مدارک موردنیاز با مشکل مواجه شد.";

                return;
            }
            foreach (var item in response.Payload)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Document: {item.DocumentTypeTitle} | " +
                    $"DocumentTypeId: {item.DocumentTypeId} | " +
                    $"Section: {(int)item.Section} | " +
                    $"SectionName: {item.Section}");
            }
            foreach (var item in response.Payload.OrderBy(x => x.DisplayOrder))
            {
                var document = new RequiredDocumentModel
                {
                    Id = item.Id,
                    DocumentTypeId = item.DocumentTypeId,
                    Title = item.DocumentTypeTitle,
                    IsRequired = item.IsRequired,
                    DisplayOrder = item.DisplayOrder,
                    Section = item.Section
                };

                // مجموعه اصلی
                RequiredDocuments.Add(document);

                // قرار دادن همان نمونه در مجموعه مربوط به بخش خودش
                switch (document.Section)
                {
                    case RequestDocumentSection.IdentityVerification:
                        IdentityDocuments.Add(document);
                        break;

                    case RequestDocumentSection.OrganizationDocuments:
                        OrganizationDocuments.Add(document);
                        break;

                    case RequestDocumentSection.ProfessionalDocuments:
                        ProfessionalDocuments.Add(document);
                        break;

                    case RequestDocumentSection.BranchDocuments:
                        BranchDocuments.Add(document);
                        break;
                }
            }

            _loadedRequestTypeId = requestTypeId;
        }
        catch (Exception)
        {
            ValidationMessage = "خطا در دریافت مدارک موردنیاز.";
        }
        finally
        {
            IsLoadingRequiredDocuments = false;
        }
    }

    private static List<RegistrationStep> GetOrganizationManagerSteps()
    {
        return
        [
            RegistrationStep.PersonalInformation,
            RegistrationStep.IdentityVerification,
            RegistrationStep.OrganizationRegistration,
            RegistrationStep.SalonLocation,
            RegistrationStep.MainBranch,
            RegistrationStep.FinalReview
        ];
    }

    private static List<RegistrationStep> GetBeauticianSteps()
    {
        return
        [
            RegistrationStep.PersonalInformation,
            RegistrationStep.IdentityVerification,
            RegistrationStep.ProfessionalInformation,
            RegistrationStep.ServicesExpertise,
            RegistrationStep.WorkLocations,
            RegistrationStep.FinalReview
        ];
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("SelectedUpgradeType", out var value))
            return;

        if (value is not UpgradeType type)
            return;

        Initialize(type);
    }

    #endregion

    #region Step Properties

    public string PageTitle => "تکمیل اطلاعات حساب";

    public string StepCounter =>
        _steps.Count == 0
            ? "۰ از ۰"
            : $"{CurrentStepIndex + 1} از {_steps.Count}";

    public string CurrentStepTitle =>
        _steps.Count == 0 || CurrentStepIndex < 0 || CurrentStepIndex >= _steps.Count
            ? string.Empty
            : GetStepTitle(_steps[CurrentStepIndex]);

    public double Progress =>
        _steps.Count == 0 || CurrentStepIndex < 0 || CurrentStepIndex >= _steps.Count
            ? 0
            : (CurrentStepIndex + 1d) / _steps.Count;

    public string ContinueText =>
        IsLastStep ? "ثبت نهایی" : "ادامه";

    public bool CanGoBack => CurrentStepIndex > 0;

    private bool IsLastStep =>
        _steps.Count > 0 &&
        CurrentStepIndex == _steps.Count - 1;

    #endregion

    #region Current Step Visibility

    public bool IsPersonalStep =>
        IsCurrentStep(RegistrationStep.PersonalInformation);

    public bool IsIdentityStep =>
        IsCurrentStep(RegistrationStep.IdentityVerification);

    public bool IsOrganizationRegistrationStep =>
        IsCurrentStep(RegistrationStep.OrganizationRegistration);

    public bool IsOrganizationLocationStep =>
        IsCurrentStep(RegistrationStep.SalonLocation);

    public bool IsMainBranchStep =>
        IsCurrentStep(RegistrationStep.MainBranch);

    public bool IsProfessionalStep =>
        IsCurrentStep(RegistrationStep.ProfessionalInformation);

    public bool IsServicesStep =>
        IsCurrentStep(RegistrationStep.ServicesExpertise);

    public bool IsWorkLocations =>
        IsCurrentStep(RegistrationStep.WorkLocations);

    public bool IsReviewStep =>
        IsCurrentStep(RegistrationStep.FinalReview);

    public bool IsSalonOwner =>
        SelectedUpgradeType == UpgradeType.UpgradeToOrganizationManager;
    public bool IsBeautician =>
    SelectedUpgradeType == UpgradeType.UpgradeToServiceProvider;

    public bool CanContinue =>
!IsReviewStep || HasAcceptedTerms;
    private bool IsCurrentStep(RegistrationStep step)
    {
        return _steps.Count > 0 &&
               CurrentStepIndex >= 0 &&
               CurrentStepIndex < _steps.Count &&
               _steps[CurrentStepIndex] == step;
    }

    private static string GetStepTitle(RegistrationStep step)
    {
        return step.GetPersianTitle();
    }

    #endregion

    #region Property Change Notifications

    partial void OnSelectedUpgradeTypeChanged(UpgradeType? value)
    {
        OnPropertyChanged(nameof(IsSalonOwner));
    }

    partial void OnCurrentStepIndexChanged(int value)
    {
        NotifyStepPropertiesChanged();

        OnPropertyChanged(nameof(CanContinue));

        if (IsOrganizationLocationStep)
            _ = InitializeGeographyAsync();

        if (IsReviewStep)
            RefreshReviewData();
    }

    private void NotifyStepPropertiesChanged()
    {
        OnPropertyChanged(nameof(StepCounter));
        OnPropertyChanged(nameof(CurrentStepTitle));
        OnPropertyChanged(nameof(Progress));
        OnPropertyChanged(nameof(ContinueText));
        OnPropertyChanged(nameof(CanGoBack));

        OnPropertyChanged(nameof(IsPersonalStep));
        OnPropertyChanged(nameof(IsIdentityStep));
        OnPropertyChanged(nameof(IsOrganizationRegistrationStep));
        OnPropertyChanged(nameof(IsOrganizationLocationStep));
        OnPropertyChanged(nameof(IsMainBranchStep));
        OnPropertyChanged(nameof(IsProfessionalStep));
        OnPropertyChanged(nameof(IsServicesStep));
        OnPropertyChanged(nameof(IsWorkLocations));
        OnPropertyChanged(nameof(IsReviewStep));
        OnPropertyChanged(nameof(IsSalonOwner));
        OnPropertyChanged(nameof(IsBeautician));
    }

    #endregion
}
