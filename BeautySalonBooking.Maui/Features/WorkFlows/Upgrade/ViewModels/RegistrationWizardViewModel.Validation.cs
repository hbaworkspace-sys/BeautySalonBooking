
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
        // TODO: Validate personal information
        return true;
    }

    private bool ValidateIdentityVerification()
    {
        ValidationMessage = null;

        if (IsLoadingRequiredDocuments)
        {
            ValidationMessage =
                "لطفاً منتظر دریافت مدارک موردنیاز بمانید.";

            return false;
        }

        if (RequiredDocuments.Count == 0)
        {
            ValidationMessage =
                "مدارک موردنیاز دریافت نشده‌اند. لطفاً دوباره تلاش کنید.";

            return false;
        }

        foreach (var document in RequiredDocuments)
        {
            document.ErrorMessage = null;

            if (document.IsRequired && !document.HasFile)
            {
                document.ErrorMessage =
                    "بارگذاری این مدرک الزامی است.";

                ValidationMessage =
                    $"لطفاً مدرک «{document.Title}» را بارگذاری کنید.";

                return false;
            }
        }

        return true;
    }

    private bool ValidateOrganizationRegistration()
    {
        // TODO: Validate organization information
        return true;
    }

    private bool ValidateSalonLocation()
    {
        // TODO: Validate salon location
        return true;
    }

    private bool ValidateMainBranch()
    {
        // TODO: Validate main branch
        return true;
    }

    private bool ValidateProfessionalInformation()
    {
        // TODO: Validate professional information
        return true;
    }

    private bool ValidateServicesExpertise()
    {
        //if (ServicesExpertise.SelectedExpertiseIds.Count == 0)
        //{
        //    ValidationMessage = "حداقل یک تخصص را انتخاب کنید.";
        //    return false;
        //}

        return true;
    }
    private bool ValidateWorkLocations()
    {
        // TODO: Validate WorkLocations
        return true;
    }

    #endregion
}
