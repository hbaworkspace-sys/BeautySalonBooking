using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;
using System.Net.Mail;
using System.Text;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.ViewModels;

public partial class RegistrationWizardViewModel
{
    #region Step Validation

    private bool ValidateCurrentStep()
    {
        if (_steps.Count == 0 ||
            CurrentStepIndex < 0 ||
            CurrentStepIndex >= _steps.Count)
        {
            return false;
        }

        return _steps[CurrentStepIndex] switch
        {
            RegistrationStep.PersonalInformation =>
                ValidatePersonalInformation(),

            RegistrationStep.IdentityVerification =>
                ValidateIdentityVerification(),

            RegistrationStep.OrganizationRegistration =>
                ValidateOrganizationRegistration(),

            RegistrationStep.SalonLocation =>
                ValidateSalonLocation(),

            RegistrationStep.MainBranch =>
                ValidateMainBranch(),

            RegistrationStep.ProfessionalInformation =>
                ValidateProfessionalInformation(),

            RegistrationStep.ServicesExpertise =>
                ValidateServicesExpertise(),

            RegistrationStep.WorkLocations =>
                ValidateWorkLocations(),

            RegistrationStep.FinalReview => true,

            _ => false
        };
    }

    #endregion

    #region Individual Step Validations

    private bool ValidatePersonalInformation()
    {
        //ValidationMessage = null;

        //var info = PersonalInformation;

        //if (string.IsNullOrWhiteSpace(info.FirstName))
        //{
        //    ValidationMessage = "لطفاً نام خود را وارد کنید.";
        //    return false;
        //}

        //if (string.IsNullOrWhiteSpace(info.LastName))
        //{
        //    ValidationMessage = "لطفاً نام خانوادگی خود را وارد کنید.";
        //    return false;
        //}

        //if (string.IsNullOrWhiteSpace(info.FatherName))
        //{
        //    ValidationMessage = "لطفاً نام پدر خود را وارد کنید.";
        //    return false;
        //}

        ////var nationalCode = NormalizeDigits(info.NationalCode);

        ////if (nationalCode.Length != 10)
        ////{
        ////    ValidationMessage = "کد ملی باید ۱۰ رقم باشد.";
        ////    return false;
        ////}

        ////var mobileNumber = NormalizeDigits(info.MobileNumber);

        ////if (mobileNumber.Length != 11 ||
        ////    !mobileNumber.StartsWith("9"))
        ////{
        ////    ValidationMessage = "شماره موبایل معتبر نیست.";
        ////    return false;
        ////}

        //var birthCertificateNumber = NormalizeDigits(info.BirthCertificateNumber);

        //if (birthCertificateNumber.Length == 0)
        //{
        //    ValidationMessage = "لطفاً شماره شناسنامه خود را وارد کنید.";
        //    return false;
        //}
        //if (string.IsNullOrWhiteSpace(info.BirthCertificateSerial))
        //{
        //    ValidationMessage = "لطفاً شماره سریال خود را وارد کنید.";
        //    return false;
        //}
        //// ایمیل اختیاری است؛ اما در صورت ورود باید معتبر باشد.
        //if (!string.IsNullOrWhiteSpace(info.Email) &&
        //    !MailAddress.TryCreate(info.Email.Trim(), out _))
        //{
        //    ValidationMessage = "آدرس ایمیل واردشده معتبر نیست.";
        //    return false;
        //}

        return true;
    }

    private bool ValidateIdentityVerification()
    {
        //ValidationMessage = null;

        //if (IsLoadingRequiredDocuments)
        //{
        //    ValidationMessage =
        //        "لطفاً منتظر دریافت مدارک موردنیاز بمانید.";

        //    return false;
        //}

        //if (IdentityDocuments.Count == 0)
        //{
        //    ValidationMessage =
        //        "مدارک احراز هویت دریافت نشده‌اند. لطفاً دوباره تلاش کنید.";

        //    return false;
        //}

        return ValidateRequiredDocuments(
            IdentityDocuments,
            "احراز هویت");
    }

    private bool ValidateOrganizationRegistration()
    {
        //ValidationMessage = null;

        //var info = OrganizationInformation;

        //if (string.IsNullOrWhiteSpace(info.Title))
        //{
        //    ValidationMessage = "لطفاً نام سازمان را وارد کنید.";
        //    return false;
        //}

        //if (info.SelectedTypeOption is null)
        //{
        //    ValidationMessage = "لطفاً نوع سازمان را انتخاب کنید.";
        //    return false;
        //}

        //if (string.IsNullOrWhiteSpace(info.LicenseNumber))
        //{
        //    ValidationMessage = "لطفاً شماره مجوز کسب‌وکار را وارد کنید.";
        //    return false;
        //}

        // اعتبارسنجی مدارک الزامی سازمان
        return ValidateRequiredDocuments(
            OrganizationDocuments,
            "سازمان");
    }

    private bool ValidateSalonLocation()
    {
        ValidationMessage = null;

        //    var location = OrganizationLocation;

        //    if (location.Country is null)
        //    {
        //        ValidationMessage = "لطفاً کشور را انتخاب کنید.";
        //        return false;
        //    }

        //    if (location.Province is null)
        //    {
        //        ValidationMessage = "لطفاً استان را انتخاب کنید.";
        //        return false;
        //    }

        //    if (location.County is null)
        //    {
        //        ValidationMessage = "لطفاً شهرستان را انتخاب کنید.";
        //        return false;
        //    }

        //    if (string.IsNullOrWhiteSpace(location.FullAddress))
        //    {
        //        ValidationMessage = "لطفاً نشانی کامل سازمان را وارد کنید.";
        //        return false;
        //    }

        //    var postalCode = NormalizeDigits(location.PostalCode);

        //    if (postalCode.Length != 10)
        //    {
        //        ValidationMessage = "کد پستی باید ۱۰ رقم باشد.";
        //        return false;
        //    }

        return true;
    }

    private bool ValidateMainBranch()
    {
        ValidationMessage = null;

        //var branch = MainBranchInformation;

        //if (string.IsNullOrWhiteSpace(branch.BranchName))
        //{
        //    ValidationMessage = "لطفاً نام شعبه اصلی را وارد کنید.";
        //    return false;
        //}

        //if (string.IsNullOrWhiteSpace(branch.PhoneNumber))
        //{
        //    ValidationMessage = "لطفاً شماره تماس شعبه را وارد کنید.";
        //    return false;
        //}

        //if (string.IsNullOrWhiteSpace(branch.Address))
        //{
        //    ValidationMessage = "لطفاً نشانی شعبه را وارد کنید.";
        //    return false;
        //}

        //if (!branch.WorkingDays.Any(x => x.IsSelected))
        //{
        //    ValidationMessage = "لطفاً حداقل یک روز کاری انتخاب کنید.";
        //    return false;
        //}

        //if (branch.OpeningTime >= branch.ClosingTime)
        //{
        //    ValidationMessage =
        //        "ساعت پایان فعالیت باید بعد از ساعت شروع باشد.";

        //    return false;
        //}

        // اعتبارسنجی مدارک الزامی شعبه
        return ValidateRequiredDocuments(
            BranchDocuments,
            "شعبه");
    }

    private bool ValidateProfessionalInformation()
    {
        ValidationMessage = null;

        //var info = ProfessionalInformation;

        //if (string.IsNullOrWhiteSpace(info.DisplayName))
        //{
        //    ValidationMessage =
        //        "لطفاً نام نمایشی خود را وارد کنید.";

        //    return false;
        //}

        //if (string.IsNullOrEmpty(info.YearsOfExperience))
        //{
        //    ValidationMessage =
        //        "لطفاً میزان سابقه فعالیت خود را انتخاب کنید.";

        //    return false;
        //}

        // بیوگرافی، تصویر پروفایل و گواهینامه‌ها اختیاری هستند.

        // مدارک تخصصی که از API دریافت شده‌اند
        return ValidateRequiredDocuments(
            ProfessionalDocuments,
            "تخصصی");
    }

    private bool ValidateServicesExpertise()
    {
        ValidationMessage = null;

        //if (ServicesExpertise.SelectedExpertiseIds.Count == 0)
        //{
        //    ValidationMessage =
        //        "لطفاً حداقل یک تخصص یا مهارت را انتخاب کنید.";

        //    return false;
        //}

        return true;
    }

    private bool ValidateWorkLocations()
    {
        ValidationMessage = null;

        //if (WorkLocations.SelectedOrganizations.Count == 0)
        //{
        //    ValidationMessage = "لطفاً حداقل یک سازمان برای فعالیت انتخاب کنید.";
        //    return false;
        //}

        //if (WorkLocations.SelectedBranches.Count == 0)
        //{
        //    ValidationMessage = "لطفاً حداقل یک شعبه برای فعالیت انتخاب کنید.";
        //    return false;
        //}

        //var branchWithoutServices =
        //    WorkLocations.SelectedBranches.FirstOrDefault(
        //        x => x.ServiceSelection.SelectedBranchServiceIds.Count == 0);

        //if (branchWithoutServices is not null)
        //{
        //    ValidationMessage =
        //        $"لطفاً خدمات خود را در شعبه «{branchWithoutServices.Title}» انتخاب کنید.";

        //    return false;
        //}

        return true;
    }
    #endregion

    #region Document Validation

    private bool ValidateRequiredDocuments(
        IEnumerable<RequiredDocumentModel> documents,
        string sectionTitle)
    {
        //foreach (var document in documents)
        //{
        //    document.ErrorMessage = null;

        //    if (document.IsRequired && !document.HasFile)
        //    {
        //        document.ErrorMessage =
        //            "بارگذاری این مدرک الزامی است.";

        //        ValidationMessage =
        //            $"لطفاً مدرک «{document.Title}» را بارگذاری کنید.";

        //        return false;
        //    }
        //}

        return true;
    }

    #endregion

    #region Validation Helpers

    private static string NormalizeDigits(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        var builder = new StringBuilder(value.Length);

        foreach (var character in value)
        {
            if (character >= '0' && character <= '9')
            {
                builder.Append(character);
            }
            else if (character >= '۰' && character <= '۹')
            {
                builder.Append((char)('0' + character - '۰'));
            }
            else if (character >= '٠' && character <= '٩')
            {
                builder.Append((char)('0' + character - '٠'));
            }
        }

        return builder.ToString();
    }

    #endregion
}