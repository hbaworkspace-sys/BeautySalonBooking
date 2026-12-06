using BeautySalonBooking.Maui.Common.Models;
using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.ViewModels;

public partial class RegistrationWizardViewModel
{
    #region Final Review Models

    public ReviewSectionModel PersonalReviewSection { get; } = new()
    {
        Title = "اطلاعات شخصی",
        IconText = "👤",
        EditKey = "personal"
    };

    public ReviewSectionModel IdentityReviewSection { get; } = new()
    {
        Title = "احراز هویت",
        IconText = "🪪",
        EditKey = "identity"
    };

    public ReviewSectionModel OrganizationReviewSection { get; } = new()
    {
        Title = "اطلاعات سازمان",
        IconText = "🏢",
        EditKey = "organization"
    };

    public ReviewSectionModel LocationReviewSection { get; } = new()
    {
        Title = "موقعیت مکانی",
        IconText = "📍",
        EditKey = "location"
    };

    public ReviewSectionModel MainBranchReviewSection { get; } = new()
    {
        Title = "شعبه اصلی",
        IconText = "🏬",
        EditKey = "branch"
    };

    public ReviewSectionModel ProfessionalReviewSection { get; } = new()
    {
        Title = "اطلاعات حرفه‌ای",
        IconText = "💼",
        EditKey = "professional"
    };

    public ReviewSectionModel ServicesReviewSection { get; } = new()
    {
        Title = "خدمات و مهارت‌ها",
        IconText = "✂️",
        EditKey = "services"
    };

    public ReviewSectionModel WorkLocationsReviewSection { get; } = new()
    {
        Title = "محل‌های فعالیت",
        IconText = "🏢",
        EditKey = "workLocations"
    };

    public ObservableCollection<ReviewDocumentModel> ReviewDocuments { get; } = [];

    [ObservableProperty] private bool hasAcceptedTerms;
    partial void OnHasAcceptedTermsChanged(bool value)
    {
        OnPropertyChanged(nameof(CanSubmitReview));
        OnPropertyChanged(nameof(CanContinue));
    }

    public bool CanSubmitReview => HasAcceptedTerms;
    #endregion

    #region Final Review

    private void RefreshReviewData()
    {
        BuildPersonalReview();
        BuildIdentityReview();

        if (IsSalonOwner)
        {
            BuildOrganizationReview();
            BuildLocationReview();
            BuildMainBranchReview();
        }
        else
        {
            BuildProfessionalReview();
            BuildServicesReview();
            BuildWorkLocationsReview();
        }

        BuildReviewDocuments();
    }

    #region Personal Information

    private void BuildPersonalReview()
    {
        PersonalReviewSection.Rows.Clear();

        AddReviewRow(
            PersonalReviewSection,
            "نام",
            PersonalInformation.FirstName);

        AddReviewRow(
            PersonalReviewSection,
            "نام خانوادگی",
            PersonalInformation.LastName);

        AddReviewRow(
            PersonalReviewSection,
            "نام پدر",
            PersonalInformation.FatherName);

        AddReviewRow(
            PersonalReviewSection,
            "تاریخ تولد",
            PersonalInformation.BirthDate);

        AddReviewRow(
            PersonalReviewSection,
            "کد ملی",
            PersonalInformation.NationalCode);

        AddReviewRow(
            PersonalReviewSection,
            "سریال شناسنامه",
            PersonalInformation.BirthCertificateSerial);

        AddReviewRow(
            PersonalReviewSection,
            "شماره موبایل",
            PersonalInformation.MobileNumber);

        AddReviewRow(
            PersonalReviewSection,
            "ایمیل",
            PersonalInformation.Email);
    }

    #endregion

    #region Identity Verification

    private void BuildIdentityReview()
    {
        IdentityReviewSection.Rows.Clear();

        AddReviewRow(
            IdentityReviewSection,
            "تعداد مدارک موردنیاز",
            RequiredDocuments.Count.ToString());

        AddReviewRow(
            IdentityReviewSection,
            "مدارک بارگذاری‌شده",
            RequiredDocuments.Count(x => x.HasFile).ToString());

        foreach (var document in RequiredDocuments)
        {
            AddReviewRow(
                IdentityReviewSection,
                document.Title,
                document.HasFile
                    ? document.FileName
                    : document.IsRequired
                        ? "بارگذاری نشده"
                        : "بارگذاری نشده (اختیاری)");
        }
    }
    #endregion

    #region Organization Information

    private void BuildOrganizationReview()
    {
        OrganizationReviewSection.Rows.Clear();

        AddReviewRow(
            OrganizationReviewSection,
            "عنوان سازمان",
            OrganizationInformation.Title);

        AddReviewRow(
            OrganizationReviewSection,
            "نوع سازمان",
            OrganizationInformation.SelectedTypeOption?.Title);

        AddReviewRow(
            OrganizationReviewSection,
            "شماره مجوز",
            OrganizationInformation.LicenseNumber);

        AddReviewRow(
            OrganizationReviewSection,
            "تلفن",
            OrganizationInformation.PhoneNumber);

        AddReviewRow(
            OrganizationReviewSection,
            "اینستاگرام",
            OrganizationInformation.Instagram);

        AddReviewRow(
            OrganizationReviewSection,
            "توضیحات",
            OrganizationInformation.Description);

        AddReviewRow(
            OrganizationReviewSection,
            "نام فایل لوگو",
            OrganizationInformation.LogoFileName);
    }

    #endregion

    #region Organization Location

    private void BuildLocationReview()
    {
        LocationReviewSection.Rows.Clear();

        AddReviewRow(
            LocationReviewSection,
            "استان",
            OrganizationLocation.Province?.Name);

        AddReviewRow(
            LocationReviewSection,
            "شهرستان",
            OrganizationLocation.County?.Name);

        AddReviewRow(
            LocationReviewSection,
            "بخش",
            OrganizationLocation.District?.Name);

        AddReviewRow(
            LocationReviewSection,
            "دهستان",
            OrganizationLocation.RuralDistrict?.Name);

        AddReviewRow(
            LocationReviewSection,
            "روستا",
            OrganizationLocation.Village?.Name);

        AddReviewRow(
            LocationReviewSection,
            "نشانی",
            OrganizationLocation.FullAddress);

        AddReviewRow(
            LocationReviewSection,
            "کد پستی",
            OrganizationLocation.PostalCode);

        AddReviewRow(
            LocationReviewSection,
            "مختصات",
            OrganizationLocation.CoordinateText);
    }

    #endregion

    #region Main Branch

    private void BuildMainBranchReview()
    {
        MainBranchReviewSection.Rows.Clear();

        AddReviewRow(
            MainBranchReviewSection,
            "نام شعبه",
            MainBranchInformation.BranchName);

        AddReviewRow(
            MainBranchReviewSection,
            "شماره تماس",
            MainBranchInformation.PhoneNumber);

        AddReviewRow(
            MainBranchReviewSection,
            "آدرس",
            MainBranchInformation.Address);

        var workingDays = string.Join(
            "، ",
            MainBranchInformation.WorkingDays
                .Where(x => x.IsSelected)
                .Select(x => x.Title));

        AddReviewRow(
            MainBranchReviewSection,
            "روزهای کاری",
            workingDays);

        AddReviewRow(
            MainBranchReviewSection,
            "ساعت شروع",
            MainBranchInformation.OpeningTime.ToString(@"hh\:mm"));

        AddReviewRow(
            MainBranchReviewSection,
            "ساعت پایان",
            MainBranchInformation.ClosingTime.ToString(@"hh\:mm"));

        AddReviewRow(
            MainBranchReviewSection,
            "توضیحات",
            MainBranchInformation.AdditionalInformation);
    }

    #endregion

    #region Professional Information

    private void BuildProfessionalReview()
    {
        ProfessionalReviewSection.Rows.Clear();

        AddReviewRow(
            ProfessionalReviewSection,
            "نام حرفه‌ای",
            ProfessionalInformation.DisplayName);

        AddReviewRow(
            ProfessionalReviewSection,
            "سابقه فعالیت",
                string.IsNullOrEmpty(ProfessionalInformation.YearsOfExperience)
                ? null
                : $"{ProfessionalInformation.YearsOfExperience} سال");

        AddReviewRow(
            ProfessionalReviewSection,
            "بیوگرافی",
            ProfessionalInformation.Biography);

        AddReviewRow(
            ProfessionalReviewSection,
            "تصویر پروفایل",
            GetFileName(
                ProfessionalInformation.ProfilePhotoFileName));

        AddReviewRow(
            ProfessionalReviewSection,
            "تعداد مدارک تخصصی",
            ProfessionalInformation.Certificates.Count.ToString());
    }

    #endregion

    #region Services and Expertise

    private void BuildServicesReview()
    {
        ServicesReviewSection.Rows.Clear();

        var selectedCategories =
            ServicesExpertise.SelectedCategories;

        AddReviewRow(
            ServicesReviewSection,
            "تعداد تخصص‌های انتخاب‌شده",
            selectedCategories.Count.ToString());

        AddReviewRow(
            ServicesReviewSection,
            "تخصص‌ها",
            string.Join(
                "، ",
                selectedCategories.Select(x => x.Title)));
    }

    #endregion

    #region Work Locations

    private void BuildWorkLocationsReview()
    {
        WorkLocationsReviewSection.Rows.Clear();

        var selectedOrganizations =
            WorkLocations.SelectedOrganizations;

        var selectedBranches =
            WorkLocations.SelectedBranches;

        AddReviewRow(
            WorkLocationsReviewSection,
            "تعداد سازمان‌ها",
            selectedOrganizations.Count.ToString());

        AddReviewRow(
            WorkLocationsReviewSection,
            "تعداد شعب انتخاب‌شده",
            selectedBranches.Count.ToString());

        foreach (var organization in selectedOrganizations)
        {
            AddReviewRow(
                WorkLocationsReviewSection,
                "سازمان",
                organization.Title);

            var organizationBranches = selectedBranches
                .Where(x => x.OrganizationId == organization.Id)
                .ToList();

            foreach (var branch in organizationBranches)
            {
                AddReviewRow(
                    WorkLocationsReviewSection,
                    "شعبه",
                    branch.Title);

                AddReviewRow(
                    WorkLocationsReviewSection,
                    "آدرس شعبه",
                    branch.Address);

                var selectedServiceIds =
                    branch.ServiceSelection.SelectedBranchServiceIds;

                var selectedServiceTitles = branch.AvailableServices
                    .Where(x => selectedServiceIds.Contains(x.Id))
                    .Select(x => x.ServiceTitle)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .ToList();

                AddReviewRow(
                    WorkLocationsReviewSection,
                    "خدمات انتخاب‌شده این شعبه",
                    string.Join("، ", selectedServiceTitles));
            }
        }
    }

    #endregion

    #region Review Documents

    private void BuildReviewDocuments()
    {
        ReviewDocuments.Clear();

        foreach (var document in RequiredDocuments)
        {
            ReviewDocuments.Add(new ReviewDocumentModel
            {
                DocumentType = document.DocumentTypeId.ToString(),
                Title = document.Title,
                Description = document.IsRequired
                    ? "مدرک الزامی"
                    : "مدرک اختیاری",
                IsUploaded = document.HasFile,
                IsRequired = document.IsRequired
            });
        }
    }
    #endregion

    #region Review Helpers

    private string? GetCategoryTitle(int categoryId)
    {
        return FlattenCategories(AvailableCategories)
            .FirstOrDefault(x => x.Id == categoryId)
            ?.Title;
    }

    private static IEnumerable<CategoryItemModel> FlattenCategories(
        IEnumerable<CategoryItemModel> categories)
    {
        foreach (var category in categories)
        {
            yield return category;

            foreach (var child in FlattenCategories(category.Children))
                yield return child;
        }
    }

    private static void AddReviewRow(
        ReviewSectionModel section,
        string title,
        string? value)
    {
        section.Rows.Add(new ReviewInfoRowModel
        {
            Title = title,
            Value = string.IsNullOrWhiteSpace(value)
                ? "ثبت نشده"
                : value
        });
    }

    private static string GetFileName(string? fileName)
    {
        return string.IsNullOrWhiteSpace(fileName)
            ? "انتخاب نشده"
            : fileName;
    }

    #endregion

    #endregion

    #region Review Navigation

    [RelayCommand]
    private void EditSection(string? sectionKey)
    {
        if (string.IsNullOrWhiteSpace(sectionKey) || _steps.Count == 0)
            return;

        RegistrationStep? targetStep = sectionKey switch
        {
            "personal" => RegistrationStep.PersonalInformation,
            "identity" => RegistrationStep.IdentityVerification,

            "organization" => RegistrationStep.OrganizationRegistration,
            "location" => RegistrationStep.SalonLocation,
            "branch" => RegistrationStep.MainBranch,

            "professional" => RegistrationStep.ProfessionalInformation,
            "services" => RegistrationStep.ServicesExpertise,
            "workLocations" => RegistrationStep.WorkLocations,

            _ => null
        };

        if (targetStep is null)
            return;

        var index = _steps.IndexOf(targetStep.Value);

        if (index < 0)
            return;

        ValidationMessage = null;
        CurrentStepIndex = index;
    }

    #endregion
}