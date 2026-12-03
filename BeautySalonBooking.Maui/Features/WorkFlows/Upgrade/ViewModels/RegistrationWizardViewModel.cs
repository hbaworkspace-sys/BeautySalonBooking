using BeautySalonBooking.Contracts.Branch.BranchService.Enums;
using BeautySalonBooking.Contracts.Geography.Dtos;
using BeautySalonBooking.Maui.Common.Enums;
using BeautySalonBooking.Maui.Common.Extensions;
using BeautySalonBooking.Maui.Common.Interfaces;
using BeautySalonBooking.Maui.Common.Models;
using BeautySalonBooking.Maui.Components.Popups;
using BeautySalonBooking.Maui.Features.Auth.Services;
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
    private bool _isGeographyInitialized;
    private int _geographyRequestVersion;
    private bool _isResettingLocation;
    public RegistrationWizardViewModel(
        INavigationService navigationService,
        IWorkLocationService workLocationService,
        IConfirmationPopupService confirmationPopupService,
        IRegionApiService regionApiService,
        IAuthApiService authApiService,
        IRequestApiService requestApiService)
    {
        _navigationService = navigationService;
        _workLocationService = workLocationService;
        _confirmationPopupService = confirmationPopupService;
        _regionApiService = regionApiService;
        _authApiService = authApiService;
        _requestApiService = requestApiService;

        LoadAvailableCategories();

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


    /// <summary>
    /// این دسته بندی های تستی هست 
    /// </summary>
    private void LoadAvailableCategories()
    {
        AvailableCategories.Clear();

        // سطح اول
        var beauty = new CategoryItemModel
        {
            Id = 1,
            Title = "زیبایی و آرایش",
            Level = 1
        };

        // سطح دوم
        var hair = new CategoryItemModel
        {
            Id = 2,
            ParentId = 1,
            Title = "خدمات مو",
            Level = 2
        };

        var makeup = new CategoryItemModel
        {
            Id = 3,
            ParentId = 1,
            Title = "آرایش و میکاپ",
            Level = 2
        };

        // سطح سوم
        hair.Children.Add(new CategoryItemModel
        {
            Id = 4,
            ParentId = 2,
            Title = "رنگ و مش",
            Level = 3
        });

        hair.Children.Add(new CategoryItemModel
        {
            Id = 5,
            ParentId = 2,
            Title = "کراتین مو",
            Level = 3
        });

        hair.Children.Add(new CategoryItemModel
        {
            Id = 6,
            ParentId = 2,
            Title = "کوتاهی مو",
            Level = 3
        });

        makeup.Children.Add(new CategoryItemModel
        {
            Id = 7,
            ParentId = 3,
            Title = "میکاپ عروس",
            Level = 3
        });

        makeup.Children.Add(new CategoryItemModel
        {
            Id = 8,
            ParentId = 3,
            Title = "میکاپ مجلسی",
            Level = 3
        });

        beauty.Children.Add(hair);
        beauty.Children.Add(makeup);

        // اضافه کردن به منبع اصلی
        AvailableCategories.Add(beauty);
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
}