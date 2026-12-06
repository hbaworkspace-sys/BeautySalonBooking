using BeautySalonBooking.Contracts.Branch.BranchService.Enums;
using BeautySalonBooking.Contracts.Geography.Dtos;
using BeautySalonBooking.Contracts.Request.ServiceProviderUpgrade;
using BeautySalonBooking.Maui.Common.Enums;
using BeautySalonBooking.Maui.Common.Extensions;
using BeautySalonBooking.Maui.Common.Interfaces;
using BeautySalonBooking.Maui.Common.Models;
using BeautySalonBooking.Maui.Components.Popups;
using BeautySalonBooking.Maui.Features.Auth.Services;
using BeautySalonBooking.Maui.Features.Branch.BranchService.Services;
using BeautySalonBooking.Maui.Features.Category.Services;
using BeautySalonBooking.Maui.Features.Geography.Services;
using BeautySalonBooking.Maui.Features.Request.Services;
using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;
using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.ViewModels;

public partial class RegistrationWizardViewModel : ObservableObject, IQueryAttributable
{
    #region Dependencies
    private readonly INavigationService _navigationService;
    private readonly IWorkLocationService _workLocationService;
    private readonly IConfirmationPopupService _confirmationPopupService;
    private readonly IRegionApiService _regionApiService;
    private readonly IAuthApiService _authApiService;
    private readonly IRequestApiService _requestApiService;
    private readonly ICategoryApiService _categoryApiService;
    private readonly IBranchServiceApiService _branchServiceApiService;

    private bool _isGeographyInitialized;
    private int _geographyRequestVersion;
    private bool _isResettingLocation;
    public RegistrationWizardViewModel(
        INavigationService navigationService,
        IWorkLocationService workLocationService,
        IConfirmationPopupService confirmationPopupService,
        IRegionApiService regionApiService,
        IAuthApiService authApiService,
        IRequestApiService requestApiService,
        ICategoryApiService categoryApiService,
        IBranchServiceApiService branchServiceApiService)
    {
        _navigationService = navigationService;
        _workLocationService = workLocationService;
        _confirmationPopupService = confirmationPopupService;
        _regionApiService = regionApiService;
        _authApiService = authApiService;
        _requestApiService = requestApiService;
        _categoryApiService = categoryApiService;
        _branchServiceApiService = branchServiceApiService;

        WorkLocations.PropertyChanged += OnWorkLocationsPropertyChanged;
        OrganizationLocation.PropertyChanged += OnOrganizationLocationPropertyChanged;
    }
    #endregion
    public async Task InitializeGeographyAsync()
    {
        if (_isGeographyInitialized)
            return;

        var version = ++_geographyRequestVersion;

        try
        {
            IsBusy = true;

            var response = await _regionApiService.GetByParentIdAsync();

            if (!response.IsSuccess || response.Payload == null)
            {
                ValidationMessage = response.Message;
                return;
            }

            if (version != _geographyRequestVersion)
                return;

            // پیدا کردن کشور ایران
            var iran = response.Payload.FirstOrDefault(x =>
                x.Type == Contracts.Geography.Enums.RegionType.Country &&
                x.Name.Contains("ایران"));

            if (iran == null)
            {
                ValidationMessage = "کشور ایران در اطلاعات جغرافیایی یافت نشد.";
                return;
            }

            // پاک کردن لیست قبلی
            Countries.Clear();

            // افزودن ایران به لیست کشورها
            Countries.Add(iran);

            // انتخاب پیش‌فرض کشور ایران
            OrganizationLocation.Country = iran;

            // بارگذاری استان‌های ایران
            await LoadRegionsAsync(iran.Id, Provinces, version);

            if (version == _geographyRequestVersion)
                _isGeographyInitialized = true;
        }
        catch (Exception ex)
        {
            ValidationMessage = $"خطا در دریافت اطلاعات جغرافیایی: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    #region Form Models
    public PersonalInformationModel PersonalInformation { get; } = new();
    public IdentityVerificationModel IdentityVerification { get; } = new();
    public OrganizationInformationModel OrganizationInformation { get; } = new();
    public OrganizationLocationModel OrganizationLocation { get; } = new();
    public MainBranchInformationModel MainBranchInformation { get; } = new();
    public ProfessionalInformationModel ProfessionalInformation { get; } = new();
    public ServicesExpertiseModel ServicesExpertise { get; } = new();
    public WorkLocationsModel WorkLocations { get; } = new();
    #endregion

    #region Location Collections
    public ObservableCollection<CategoryItemModel> AvailableCategories { get; } = [];
    public ObservableCollection<RegionDto> Countries { get; } = [];
    public ObservableCollection<RegionDto> Provinces { get; } = [];
    public ObservableCollection<RegionDto> Counties { get; } = [];
    public ObservableCollection<RegionDto> Districts { get; } = [];
    public ObservableCollection<RegionDto> RuralDistricts { get; } = [];
    public ObservableCollection<RegionDto> Villages { get; } = [];
    public ObservableCollection<RequiredDocumentModel> RequiredDocuments { get; }
    = [];
    #endregion

    #region State
    [ObservableProperty] private UpgradeType? selectedUpgradeType;

    [ObservableProperty] private int currentStepIndex;

    [ObservableProperty] private string? validationMessage;

    [ObservableProperty] private bool isBusy;
    #endregion

    #region Form Options
    public ObservableCollection<EnumOption<OrganizationType>> OrganizationTypes { get; } =
        new(
            Enum.GetValues<OrganizationType>()
                .Select(type => new EnumOption<OrganizationType>
                {
                    Value = type,
                    Title = type.GetPersianTitle()
                }));
    #endregion


    private bool _areSpecialtiesLoaded;

    public async Task InitializeSpecialtiesAsync()
    {
        if (_areSpecialtiesLoaded)
            return;

        try
        {
            IsBusy = true;
            ValidationMessage = null;

            AvailableCategories.Clear();

            // دریافت گروه‌های اصلی تخصص
            var rootResponse = await _categoryApiService.GetChildrenAsync(
                "SPECIALTY");

            if (!rootResponse.IsSuccess ||
                rootResponse.Payload is null)
            {
                ValidationMessage =
                    rootResponse.Message ?? "دریافت گروه‌های تخصص با خطا مواجه شد.";

                return;
            }

            foreach (var group in rootResponse.Payload.Categories
                         .OrderBy(x => x.DisplayOrder))
            {
                var groupModel = new CategoryItemModel
                {
                    Id = group.Id,
                    Title = group.Title,
                    Level = 2
                };

                // دریافت تخصص‌های زیرمجموعه هر گروه
                var childrenResponse =
                    await _categoryApiService.GetChildrenAsync(group.Code);

                if (!childrenResponse.IsSuccess ||
                    childrenResponse.Payload is null)
                {
                    ValidationMessage =
                        $"دریافت تخصص‌های گروه {group.Title} با خطا مواجه شد.";

                    AvailableCategories.Clear();
                    return;
                }

                foreach (var specialty in childrenResponse.Payload.Categories
                             .OrderBy(x => x.DisplayOrder))
                {
                    groupModel.Children.Add(new CategoryItemModel
                    {
                        Id = specialty.Id,
                        ParentId = group.Id,
                        Title = specialty.Title,
                        Level = 3
                    });
                }

                AvailableCategories.Add(groupModel);
            }

            _areSpecialtiesLoaded = true;
        }
        catch (Exception ex)
        {
            AvailableCategories.Clear();

            ValidationMessage =
                $"خطا در دریافت تخصص‌ها: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
    private async Task LoadRegionsAsync(
        int parentId,
        ObservableCollection<RegionDto> target,
        int requestVersion)
    {
        var response = await _regionApiService.GetByParentIdAsync(parentId);

        if (requestVersion != _geographyRequestVersion)
        {
            return;
        }

        if (!response.IsSuccess || response.Payload == null)
        {
            ValidationMessage = response.Message;
            return;
        }

        target.Clear();

        foreach (var region in response.Payload)
            target.Add(region);
    }

    private async void OnOrganizationLocationPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (_isResettingLocation)
            return;

        if (e.PropertyName != nameof(OrganizationLocationModel.Province) &&
            e.PropertyName != nameof(OrganizationLocationModel.County) &&
            e.PropertyName != nameof(OrganizationLocationModel.District) &&
            e.PropertyName != nameof(OrganizationLocationModel.RuralDistrict))
        {
            return;
        }

        var version = ++_geographyRequestVersion;

        try
        {
            _isResettingLocation = true;

            int? parentId = null;
            ObservableCollection<RegionDto>? target = null;

            switch (e.PropertyName)
            {
                case nameof(OrganizationLocationModel.Province):
                    OrganizationLocation.County = null;
                    OrganizationLocation.District = null;
                    OrganizationLocation.RuralDistrict = null;
                    OrganizationLocation.Village = null;

                    Counties.Clear();
                    Districts.Clear();
                    RuralDistricts.Clear();
                    Villages.Clear();

                    parentId = OrganizationLocation.Province?.Id;
                    target = Counties;
                    break;

                case nameof(OrganizationLocationModel.County):
                    OrganizationLocation.District = null;
                    OrganizationLocation.RuralDistrict = null;
                    OrganizationLocation.Village = null;

                    Districts.Clear();
                    RuralDistricts.Clear();
                    Villages.Clear();

                    parentId = OrganizationLocation.County?.Id;
                    target = Districts;
                    break;

                case nameof(OrganizationLocationModel.District):
                    OrganizationLocation.RuralDistrict = null;
                    OrganizationLocation.Village = null;

                    RuralDistricts.Clear();
                    Villages.Clear();

                    parentId = OrganizationLocation.District?.Id;
                    target = RuralDistricts;
                    break;

                case nameof(OrganizationLocationModel.RuralDistrict):
                    OrganizationLocation.Village = null;

                    Villages.Clear();

                    parentId = OrganizationLocation.RuralDistrict?.Id;
                    target = Villages;
                    break;

                default:
                    return;
            }

            _isResettingLocation = false;

            if (parentId.HasValue && target != null)
                await LoadRegionsAsync(parentId.Value, target, version);
        }
        catch (Exception ex)
        {
            ValidationMessage = $"خطا در دریافت مناطق: {ex.Message}";
        }
        finally
        {
            _isResettingLocation = false;
        }
    }

    private bool _isPersonalInformationLoaded;
    private bool _isLoadingPersonalInformation;

    private async Task LoadPersonalInformationAsync()
    {
        if (_isPersonalInformationLoaded || _isLoadingPersonalInformation)
            return;

        try
        {
            _isLoadingPersonalInformation = true;
            IsBusy = true;

            var response = await _authApiService.GetCurrentUserAsync();

            if (!response.IsSuccess || response.Payload is null)
            {
                ValidationMessage = response.Message;
                return;
            }

            var user = response.Payload;

            PersonalInformation.FirstName = user.FirstName;
            PersonalInformation.LastName = user.LastName;
            PersonalInformation.NationalCode = user.NationalCode;
            PersonalInformation.Email = user.Email;
            PersonalInformation.MobileNumber = user.PhoneNumber;
            PersonalInformation.Gender = user.Gender;
            PersonalInformation.BirthRegionId = user.BirthRegionId;

            // اطلاعات تکمیلی Person که به UserDto اضافه کرده‌ایم
            PersonalInformation.FatherName = user.FatherName;

            PersonalInformation.BirthCertificateNumber =
                user.BirthCertificateNumber;

            PersonalInformation.BirthCertificateSerial =
                user.BirthCertificateSerial;

            PersonalInformation.BirthDate =
                user.BirthDate?.ToString("yyyy/MM/dd");

            _isPersonalInformationLoaded = true;
        }
        catch (Exception ex)
        {
            ValidationMessage = $"خطا در دریافت اطلاعات پروفایل: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
            _isLoadingPersonalInformation = false;
        }
    }

    private CreateServiceProviderUpgradeRequest BuildServiceProviderSubmissionRequest()
    {
        ServiceProviderFileUploadRequest? profilePhoto = null;

        if (ProfessionalInformation.ProfilePhotoContent is { Length: > 0 })
        {
            profilePhoto = new ServiceProviderFileUploadRequest
            {
                FileName = ProfessionalInformation.ProfilePhotoFileName!,
                ContentType = GetFileContentType(
                    ProfessionalInformation.ProfilePhotoFileName!),
                Base64Content = Convert.ToBase64String(
                    ProfessionalInformation.ProfilePhotoContent)
            };
        }

        var certificates = ProfessionalInformation.Certificates
            .Where(x => x.HasFile && x.Content is { Length: > 0 })
            .Select(x => new ServiceProviderFileUploadRequest
            {
                FileName = x.FileName!,
                ContentType = GetFileContentType(x.FileName!),
                Base64Content = Convert.ToBase64String(x.Content!)
            })
            .ToList();

        var branches = WorkLocations.SelectedBranches
            .Select(x => new ServiceProviderBranchSelectionRequest
            {
                BranchId = x.Id,

                BranchServiceIds =
                    x.ServiceSelection.SelectedBranchServiceIds.ToList()
            })
            .ToList();

        return new CreateServiceProviderUpgradeRequest
        {
            DisplayName = ProfessionalInformation.DisplayName!,
            Biography = ProfessionalInformation.Biography,
            ExperienceYears = GetExperienceYears(
                ProfessionalInformation.YearsOfExperience),

            // در مدل فعلی ZIP این سه فیلد وجود ندارند.
            Instagram = null,
            Website = null,
            AdditionalInfo = null,

            SkillCategoryIds = ServicesExpertise.SelectedExpertiseIds.ToList(),

            ProfilePhoto = profilePhoto,
            Certificates = certificates,
            Branches = branches
        };
    }

    private static string GetFileContentType(string fileName)
    {
        return Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".pdf" => "application/pdf",
            _ => "application/octet-stream"
        };
    }

    private static int? GetExperienceYears(string? experience)
    {
        return experience switch
        {
            "کمتر از یک سال" => 0,
            "۱ تا ۳ سال" => 1,
            "۳ تا ۵ سال" => 3,
            "۵ تا ۱۰ سال" => 5,
            "بیشتر از ۱۰ سال" => 10,
            _ => null
        };
    }

}