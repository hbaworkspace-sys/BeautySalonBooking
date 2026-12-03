using BeautySalonBooking.Contracts.Request.OrganizationUpgrade;
using BeautySalonBooking.Maui.Components.Popups;
using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.ViewModels;

public partial class RegistrationWizardViewModel
{
    private CreateOrganizationUpgradeRequest BuildSubmissionRequest()
    {
        var documents = RequiredDocuments
            .Where(x => x.HasFile && x.FileContent is { Length: > 0 })
            .Select(x => new RequestDocumentUploadRequest
            {
                RequiredDocumentId = x.Id,
                DocumentTypeId = x.DocumentTypeId,
                FileName = x.FileName!,
                ContentType = x.ContentType!,
                Base64Content = Convert.ToBase64String(x.FileContent!)
            })
            .ToList();

        OrganizationLogoUploadRequest? logo = null;

        if (OrganizationInformation.LogoContent is { Length: > 0 })
        {
            logo = new OrganizationLogoUploadRequest
            {
                FileName = OrganizationInformation.LogoFileName!,
                ContentType = GetLogoContentType(
                    OrganizationInformation.LogoFileName!),
                Base64Content = Convert.ToBase64String(
                    OrganizationInformation.LogoContent)
            };
        }

        return new CreateOrganizationUpgradeRequest
        {
            PersonalInformation = new()
            {
                FirstName = PersonalInformation.FirstName!,
                LastName = PersonalInformation.LastName!,
                FatherName = PersonalInformation.FatherName!,
                BirthDate = PersonalInformation.BirthDate,
                NationalCode = PersonalInformation.NationalCode!,
                BirthCertificateNumber =
                    PersonalInformation.BirthCertificateNumber!,
                BirthCertificateSerial =
                    PersonalInformation.BirthCertificateSerial!,
                Email = PersonalInformation.Email,
                MobileNumber = PersonalInformation.MobileNumber!,
                Gender = PersonalInformation.Gender,
                BirthRegionId = PersonalInformation.BirthRegionId
            },

            OrganizationInformation = new()
            {
                Title = OrganizationInformation.Title!,
                Type = OrganizationInformation.SelectedType!.Value,
                LicenseNumber = OrganizationInformation.LicenseNumber!,
                Description = OrganizationInformation.Description,
                PhoneNumber = OrganizationInformation.PhoneNumber,
                Instagram = OrganizationInformation.Instagram
            },

            MainBranchInformation = new()
            {
                BranchName = MainBranchInformation.BranchName!,
                PhoneNumber = MainBranchInformation.PhoneNumber!,
                AdditionalInformation =
                    MainBranchInformation.AdditionalInformation
            },

            Location = new()
            {
                CountryId = OrganizationLocation.CountryId!.Value,
                ProvinceId = OrganizationLocation.ProvinceId!.Value,
                CountyId = OrganizationLocation.CountyId!.Value,
                DistrictId = OrganizationLocation.DistrictId,
                RuralDistrictId = OrganizationLocation.RuralDistrictId,
                VillageId = OrganizationLocation.VillageId,
                FullAddress = OrganizationLocation.FullAddress!,
                PostalCode = OrganizationLocation.PostalCode,
                Latitude = OrganizationLocation.Latitude,
                Longitude = OrganizationLocation.Longitude
            },

            Logo = logo,
            Documents = documents
        };
    }

    private static string GetLogoContentType(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        return extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            _ => "application/octet-stream"
        };
    }

    //private async Task SubmitAsync()
    //{
    //    if (IsBusy || !IsLastStep)
    //        return;

    //    if (!HasAcceptedTerms)
    //    {
    //        ValidationMessage =
    //            "برای ثبت درخواست، ابتدا باید قوانین را تأیید کنید.";

    //        return;
    //    }

    //    try
    //    {
    //        IsBusy = true;
    //        ValidationMessage = null;

    //        var confirmed =
    //            await ShowFinalSubmissionConfirmationAsync();

    //        if (!confirmed)
    //            return;

    //        var request = BuildSubmissionRequest();

    //        var response = await _requestApiService
    //            .CreateOrganizationUpgradeAsync(request);

    //        if (!response.IsSuccess || response.Payload is null)
    //        {
    //            ValidationMessage =
    //                response.Errors.Count > 0
    //                    ? string.Join(Environment.NewLine, response.Errors)
    //                    : response.Message;

    //            return;
    //        }

    //        var submittedRequest = response.Payload;

    //        var status = Enum.TryParse<RegistrationStatus>(
    //            submittedRequest.Status,
    //            true,
    //            out var parsedStatus)
    //                ? parsedStatus
    //                : RegistrationStatus.Submitted;

    //        var result = new RegistrationResultModel
    //        {
    //            Status = status,
    //            UpgradeType = SelectedUpgradeType!.Value,
    //            SubmittedAt = submittedRequest.SubmittedAt,
    //            TrackingCode = submittedRequest.TrackingCode,
    //            Title = "درخواست ثبت شد",
    //            Description = "درخواست شما با موفقیت ثبت شده است."
    //        };

    //        await _navigationService
    //            .GoToRegistrationResultAsync(result);
    //    }
    //    catch (Exception ex)
    //    {
    //        ValidationMessage =
    //            $"در ثبت درخواست مشکلی رخ داد: {ex.Message}";
    //    }
    //    finally
    //    {
    //        IsBusy = false;
    //    }
    //}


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

            var request = BuildSubmissionRequest();

            var response = await _requestApiService
                .CreateOrganizationUpgradeAsync(request);

            if (!response.IsSuccess)
            {
                ValidationMessage =
                    response.Errors.Count > 0
                        ? string.Join(Environment.NewLine, response.Errors)
                        : response.Message;

                System.Diagnostics.Debug.WriteLine(
                    $"API ERROR: {ValidationMessage}");

                return;
            }

            // شناسه درخواست ثبت‌شده
            long requestId = response.Payload;

            System.Diagnostics.Debug.WriteLine(
                $"Request submitted successfully. RequestId: {requestId}");

            var result = new RegistrationResultModel
            {
                Status = RegistrationStatus.Submitted,
                UpgradeType = SelectedUpgradeType!.Value,
                SubmittedAt = DateTime.Now,
                TrackingCode = requestId.ToString(),
                Title = "درخواست ثبت شد",
                Description =
                    $"درخواست شما با موفقیت ثبت شد. شماره درخواست: {requestId}"
            };

            await _navigationService
                .GoToRegistrationResultAsync(result);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"EXCEPTION: {ex}");

            ValidationMessage =
                $"در ثبت درخواست مشکلی رخ داد: {ex.Message}";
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
}