using BeautySalonBooking.Maui.Features.Popups;
using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.Input;
using System.IO;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.ViewModels;

public partial class RegistrationWizardViewModel
{
    #region Constants

    private const long MaxFileSize = 10 * 1024 * 1024;

    private static readonly HashSet<string> AllowedImageExtensions =
    [
        ".jpg",
        ".jpeg",
        ".png"
    ];

    private static readonly HashSet<string> AllowedDocumentExtensions =
    [
        ".jpg",
        ".jpeg",
        ".png",
        ".pdf"
    ];

    #endregion

    #region Organization Logo

    [RelayCommand]
    private async Task AddOrganizationLogoAsync()
    {
        try
        {
            var result = await FilePicker.Default.PickAsync(
                new PickOptions
                {
                    PickerTitle = "انتخاب نشان سازمان",
                    FileTypes = FilePickerFileType.Images
                });

            if (result is null)
                return;

            var extension = Path.GetExtension(result.FileName)
                .ToLowerInvariant();

            if (!AllowedImageExtensions.Contains(extension))
            {
                ValidationMessage = "فرمت تصویر انتخاب‌شده مجاز نیست.";
                return;
            }

            await using var sourceStream = await result.OpenReadAsync();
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

            OrganizationInformation.LogoContent = content;
            OrganizationInformation.LogoFileName = result.FileName;
            OrganizationInformation.LogoPreview =
                ImageSource.FromStream(() => new MemoryStream(content));

            ValidationMessage = null;
        }
        catch (Exception)
        {
            ValidationMessage = "در انتخاب نشان سازمان مشکلی رخ داد.";
        }
    }

    #endregion

    #region Identity File Commands

    [RelayCommand]
    private async Task UploadAsync(string? documentType)
    {
        if (IsBusy || string.IsNullOrWhiteSpace(documentType))
            return;

        try
        {
            ValidationMessage = null;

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
                            PickerTitle = "انتخاب مدرک هویتی",
                            FileTypes = SupportedDocumentTypes
                        }),

                _ => null
            };

            if (selectedFile is null)
                return;

            await SaveSelectedFileAsync(documentType, selectedFile);
        }
        catch (Exception)
        {
            ValidationMessage = "در انتخاب یا بارگذاری مدرک مشکلی رخ داد.";
        }
    }

    private async Task SaveSelectedFileAsync(
        string documentType,
        FileResult selectedFile)
    {
        var extension = Path.GetExtension(selectedFile.FileName)
            .ToLowerInvariant();

        if (!AllowedDocumentExtensions.Contains(extension))
        {
            SetFileError(documentType, "فرمت فایل انتخاب‌شده مجاز نیست.");
            return;
        }

        await using var sourceStream = await selectedFile.OpenReadAsync();
        using var memoryStream = new MemoryStream();

        await sourceStream.CopyToAsync(memoryStream);

        var content = memoryStream.ToArray();

        if (content.Length == 0)
        {
            SetFileError(documentType, "فایل انتخاب‌شده خالی است.");
            return;
        }

        if (content.Length > MaxFileSize)
        {
            SetFileError(documentType, "حجم فایل نباید بیشتر از ۱۰ مگابایت باشد.");
            return;
        }

        var localPath = Path.Combine(
            FileSystem.CacheDirectory,
            $"{Guid.NewGuid():N}{extension}");

        await File.WriteAllBytesAsync(localPath, content);

        ImageSource? preview = extension == ".pdf"
            ? null
            : ImageSource.FromStream(() => new MemoryStream(content));

        IdentityVerification.SetFile(
            documentType,
            selectedFile,
            content,
            localPath,
            preview);

        OnPropertyChanged(nameof(IdentityVerification));
        ValidationMessage = null;
    }

    [RelayCommand]
    private Task RemoveFileAsync(string? documentType)
    {
        if (string.IsNullOrWhiteSpace(documentType))
            return Task.CompletedTask;

        var localPath = IdentityVerification.GetLocalPath(documentType);

        IdentityVerification.RemoveFile(documentType);

        OnPropertyChanged(nameof(IdentityVerification));

        if (string.IsNullOrWhiteSpace(localPath) || !File.Exists(localPath))
            return Task.CompletedTask;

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

        return Task.CompletedTask;
    }

    [RelayCommand]
    private async Task PreviewFileAsync(string? documentType)
    {
        if (string.IsNullOrWhiteSpace(documentType))
            return;

        var localPath = IdentityVerification.GetLocalPath(documentType);

        if (string.IsNullOrWhiteSpace(localPath) || !File.Exists(localPath))
        {
            SetFileError(documentType, "فایل موردنظر در دسترس نیست.");
            return;
        }

        try
        {
            await Launcher.Default.OpenAsync(
                new OpenFileRequest(
                    "مشاهده مدرک",
                    new ReadOnlyFile(localPath)));
        }
        catch (Exception)
        {
            SetFileError(documentType, "امکان مشاهده فایل وجود ندارد.");
        }
    }

    #endregion

    #region File Errors

    private void SetFileError(string documentType, string message)
    {
        IdentityVerification.SetError(documentType, message);

        OnPropertyChanged(nameof(IdentityVerification));
    }

    #endregion

    #region Supported File Types

    private static readonly FilePickerFileType SupportedDocumentTypes =
        new(new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            [DevicePlatform.Android] =
            [
                "image/jpeg",
                "image/png",
                "application/pdf"
            ],

            [DevicePlatform.iOS] =
            [
                "public.jpeg",
                "public.png",
                "com.adobe.pdf"
            ],

            [DevicePlatform.MacCatalyst] =
            [
                "public.jpeg",
                "public.png",
                "com.adobe.pdf"
            ],

            [DevicePlatform.WinUI] =
            [
                ".jpg",
                ".jpeg",
                ".png",
                ".pdf"
            ]
        });

    #endregion

    #region Dynamic Identity File Commands

    [RelayCommand]
    private async Task UploadRequiredDocumentAsync(int documentTypeId)
    {
        var document = RequiredDocuments.FirstOrDefault(
            x => x.DocumentTypeId == documentTypeId);

        if (document is null || document.IsBusy)
            return;

        try
        {
            document.IsBusy = true;
            document.ErrorMessage = null;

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
                            PickerTitle = "انتخاب مدرک",
                            FileTypes = SupportedDocumentTypes
                        }),

                _ => null
            };

            if (selectedFile is null)
                return;

            await SaveRequiredDocumentAsync(
                document,
                selectedFile);
        }
        catch (Exception)
        {
            document.ErrorMessage =
                "در انتخاب یا بارگذاری مدرک مشکلی رخ داد.";
        }
        finally
        {
            document.IsBusy = false;
        }
    }

    private async Task SaveRequiredDocumentAsync(
    RequiredDocumentModel document,
    FileResult selectedFile)
    {
        var extension = Path.GetExtension(selectedFile.FileName)
            .ToLowerInvariant();

        if (!AllowedDocumentExtensions.Contains(extension))
        {
            document.ErrorMessage =
                "فرمت فایل انتخاب‌شده مجاز نیست.";

            return;
        }

        await using var sourceStream =
            await selectedFile.OpenReadAsync();

        using var memoryStream = new MemoryStream();

        await sourceStream.CopyToAsync(memoryStream);

        var content = memoryStream.ToArray();

        if (content.Length == 0)
        {
            document.ErrorMessage =
                "فایل انتخاب‌شده خالی است.";

            return;
        }

        if (content.Length > MaxFileSize)
        {
            document.ErrorMessage =
                "حجم فایل نباید بیشتر از ۱۰ مگابایت باشد.";

            return;
        }

        var localPath = Path.Combine(
            FileSystem.CacheDirectory,
            $"{Guid.NewGuid():N}{extension}");

        await File.WriteAllBytesAsync(localPath, content);

        var contentType = extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".pdf" => "application/pdf",
            _ => "application/octet-stream"
        };

        ImageSource? preview = extension == ".pdf"
            ? null
            : ImageSource.FromStream(
                () => new MemoryStream(content));

        // اگر قبلاً فایل انتخاب شده بود، فایل قبلی را حذف می‌کنیم.
        var previousPath = document.LocalPath;

        document.SetFile(
            selectedFile,
            content,
            localPath,
            preview,
            contentType);

        if (!string.IsNullOrWhiteSpace(previousPath) &&
            File.Exists(previousPath))
        {
            try
            {
                File.Delete(previousPath);
            }
            catch
            {
                // فایل جدید با موفقیت انتخاب شده است.
            }
        }
    }
    [RelayCommand]
    private async Task PreviewRequiredDocumentAsync(
    int documentTypeId)
    {
        var document = RequiredDocuments.FirstOrDefault(
            x => x.DocumentTypeId == documentTypeId);

        if (document is null)
            return;

        var localPath = document.LocalPath;

        if (string.IsNullOrWhiteSpace(localPath) ||
            !File.Exists(localPath))
        {
            document.ErrorMessage =
                "فایل موردنظر در دسترس نیست.";

            return;
        }

        try
        {
            await Launcher.Default.OpenAsync(
                new OpenFileRequest(
                    "مشاهده مدرک",
                    new ReadOnlyFile(localPath)));
        }
        catch
        {
            document.ErrorMessage =
                "امکان مشاهده فایل وجود ندارد.";
        }
    }

    #endregion

    [RelayCommand]
    private void RemoveRequiredDocument(int documentTypeId)
    {
        var document = RequiredDocuments.FirstOrDefault(
            x => x.DocumentTypeId == documentTypeId);

        if (document is null)
            return;

        var localPath = document.LocalPath;

        document.ClearFile();

        if (!string.IsNullOrWhiteSpace(localPath) &&
            File.Exists(localPath))
        {
            try
            {
                File.Delete(localPath);
            }
            catch
            {
                // حذف فایل از حافظه موقت ناموفق بود.
            }
        }
    }
}