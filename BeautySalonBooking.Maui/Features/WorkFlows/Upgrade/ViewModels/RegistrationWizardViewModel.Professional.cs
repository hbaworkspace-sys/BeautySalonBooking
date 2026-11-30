
using System.IO;
using BeautySalonBooking.Maui.Features.Popups;
using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;
using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.ViewModels;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.Input;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.ViewModels;

public partial class RegistrationWizardViewModel
{
    #region Experience Options

    public IReadOnlyList<string> ExperienceOptions { get; } =
    [
        "کمتر از یک سال",
        "۱ تا ۳ سال",
        "۳ تا ۵ سال",
        "۵ تا ۱۰ سال",
        "بیشتر از ۱۰ سال"
    ];

    #endregion

    #region Profile Photo Commands

    [RelayCommand]
    private async Task AddProfilePhotoAsync()
    {
        try
        {
            var selectedFile = await FilePicker.Default.PickAsync(
                new PickOptions
                {
                    PickerTitle = "انتخاب تصویر پروفایل",
                    FileTypes = FilePickerFileType.Images
                });

            if (selectedFile is null)
                return;

            var extension = Path.GetExtension(selectedFile.FileName)
                .ToLowerInvariant();

            if (!AllowedImageExtensions.Contains(extension))
            {
                ValidationMessage = "فرمت تصویر انتخاب‌شده مجاز نیست.";
                return;
            }

            await using var sourceStream = await selectedFile.OpenReadAsync();
            using var memoryStream = new MemoryStream();

            await sourceStream.CopyToAsync(memoryStream);

            var content = memoryStream.ToArray();

            if (content.Length == 0)
            {
                ValidationMessage = "فایل انتخاب‌شده خالی است.";
                return;
            }

            if (content.Length > MaxFileSize)
            {
                ValidationMessage = "حجم تصویر نباید بیشتر از ۱۰ مگابایت باشد.";
                return;
            }

            var localPath = Path.Combine(
                FileSystem.CacheDirectory,
                $"{Guid.NewGuid():N}{extension}");

            await File.WriteAllBytesAsync(localPath, content);

            var oldPath = ProfessionalInformation.ProfilePhotoLocalPath;

            ProfessionalInformation.ProfilePhotoFile = selectedFile;
            ProfessionalInformation.ProfilePhotoFileName = selectedFile.FileName;
            ProfessionalInformation.ProfilePhotoContent = content;
            ProfessionalInformation.ProfilePhotoLocalPath = localPath;
            ProfessionalInformation.ProfilePhotoPreview =
                ImageSource.FromStream(() => new MemoryStream(content));

            DeleteTemporaryFile(oldPath);

            ValidationMessage = null;
        }
        catch (Exception)
        {
            ValidationMessage = "در انتخاب تصویر پروفایل مشکلی رخ داد.";
        }
    }

    [RelayCommand]
    private Task RemoveProfilePhotoAsync()
    {
        var localPath = ProfessionalInformation.ProfilePhotoLocalPath;

        ProfessionalInformation.ProfilePhotoFile = null;
        ProfessionalInformation.ProfilePhotoFileName = null;
        ProfessionalInformation.ProfilePhotoContent = null;
        ProfessionalInformation.ProfilePhotoLocalPath = null;
        ProfessionalInformation.ProfilePhotoPreview = null;

        DeleteTemporaryFile(localPath);

        return Task.CompletedTask;
    }

    #endregion

    #region Certificate Commands

    [RelayCommand]
    private void AddCertificate()
    {
        ProfessionalInformation.Certificates.Add(
            new ProfessionalCertificateModel());
    }

    [RelayCommand]
    private async Task UploadCertificateAsync(
        ProfessionalCertificateModel? certificate)
    {
        if (certificate is null)
            return;

        try
        {
            certificate.ErrorMessage = null;

            var popup = new FileSourcePickerPopup();
            var result = await Shell.Current.ShowPopupAsync(popup);

            if (result is not FileSelectionSource source)
                return;

            FileResult? selectedFile = source switch
            {
                FileSelectionSource.Camera =>
                    await MediaPicker.Default.CapturePhotoAsync(),

                FileSelectionSource.Gallery =>
                    await MediaPicker.Default.PickPhotoAsync(),

                FileSelectionSource.File =>
                    await FilePicker.Default.PickAsync(
                        new PickOptions
                        {
                            PickerTitle = "انتخاب گواهینامه",
                            FileTypes = SupportedDocumentTypes
                        }),

                _ => null
            };

            if (selectedFile is null)
                return;

            var extension = Path.GetExtension(selectedFile.FileName)
                .ToLowerInvariant();

            if (!AllowedDocumentExtensions.Contains(extension))
            {
                certificate.ErrorMessage = "فرمت فایل انتخاب‌شده مجاز نیست.";
                return;
            }

            await using var sourceStream = await selectedFile.OpenReadAsync();
            using var memoryStream = new MemoryStream();

            await sourceStream.CopyToAsync(memoryStream);

            var content = memoryStream.ToArray();

            if (content.Length == 0)
            {
                certificate.ErrorMessage = "فایل انتخاب‌شده خالی است.";
                return;
            }

            if (content.Length > MaxFileSize)
            {
                certificate.ErrorMessage =
                    "حجم فایل نباید بیشتر از ۱۰ مگابایت باشد.";
                return;
            }

            var localPath = Path.Combine(
                FileSystem.CacheDirectory,
                $"{Guid.NewGuid():N}{extension}");

            await File.WriteAllBytesAsync(localPath, content);

            var oldPath = certificate.LocalPath;

            certificate.File = selectedFile;
            certificate.FileName = selectedFile.FileName;
            certificate.FileSizeText = FormatFileSize(content.Length);
            certificate.Content = content;
            certificate.LocalPath = localPath;

            certificate.PreviewSource = extension == ".pdf"
                ? null
                : ImageSource.FromStream(() => new MemoryStream(content));

            certificate.FileTypeText = extension == ".pdf"
                ? "PDF"
                : "تصویر";

            certificate.HasFile = true;

            // انتخاب فایل به معنی آپلود یا تأیید آن نیست.
            certificate.IsUploaded = false;

            certificate.ErrorMessage = null;

            DeleteTemporaryFile(oldPath);

            ValidationMessage = null;
        }
        catch (Exception)
        {
            certificate.ErrorMessage =
                "در انتخاب یا بارگذاری گواهینامه مشکلی رخ داد.";
        }
    }

    [RelayCommand]
    private Task RemoveCertificateAsync(
        ProfessionalCertificateModel? certificate)
    {
        if (certificate is null)
            return Task.CompletedTask;

        var localPath = certificate.LocalPath;

        certificate.File = null;
        certificate.FileName = null;
        certificate.FileSizeText = null;
        certificate.FileTypeText = null;
        certificate.Content = null;
        certificate.LocalPath = null;
        certificate.PreviewSource = null;
        certificate.ErrorMessage = null;
        certificate.HasFile = false;
        certificate.IsUploaded = false;

        DeleteTemporaryFile(localPath);

        return Task.CompletedTask;
    }

    [RelayCommand]
    private async Task PreviewCertificateAsync(
        ProfessionalCertificateModel? certificate)
    {
        if (certificate is null)
            return;

        var localPath = certificate.LocalPath;

        if (string.IsNullOrWhiteSpace(localPath) ||
            !File.Exists(localPath))
        {
            certificate.ErrorMessage = "فایل موردنظر در دسترس نیست.";
            return;
        }

        try
        {
            await Launcher.Default.OpenAsync(
                new OpenFileRequest(
                    "مشاهده گواهینامه",
                    new ReadOnlyFile(localPath)));
        }
        catch (Exception)
        {
            certificate.ErrorMessage = "امکان مشاهده فایل وجود ندارد.";
        }
    }

    #endregion

    #region Temporary File Management

    private void DeleteTemporaryFile(string? localPath)
    {
        if (string.IsNullOrWhiteSpace(localPath) ||
            !File.Exists(localPath))
        {
            return;
        }

        try
        {
            File.Delete(localPath);
        }
        catch (IOException)
        {
            ValidationMessage = "حذف فایل موقت با مشکل مواجه شد.";
        }
        catch (UnauthorizedAccessException)
        {
            ValidationMessage = "دسترسی لازم برای حذف فایل وجود ندارد.";
        }
    }

    private static string FormatFileSize(long bytes)
    {
        return bytes < 1024 * 1024
            ? $"{bytes / 1024d:0.##} KB"
            : $"{bytes / (1024d * 1024d):0.##} MB";
    }

    #endregion
}
