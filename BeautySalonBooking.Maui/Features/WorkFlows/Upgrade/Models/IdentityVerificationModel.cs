using BeautySalonBooking.Contracts.Common.Enums;
using BeautySalonBooking.Maui.Common.Enums;
using BeautySalonBooking.Maui.Common.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.ViewModels;

public partial class IdentityVerificationModel : ObservableObject
{
    #region Front

    [ObservableProperty]
    private DocumentStatus status = DocumentStatus.Approved;

    public string StatusTitle => Status.GetPersianTitle();

    public StatusDisplayType StatusDisplayType => Status switch
    {
        DocumentStatus.NotUploaded => StatusDisplayType.Neutral,
        DocumentStatus.Uploaded => StatusDisplayType.Pending,
        DocumentStatus.PendingReview => StatusDisplayType.Pending,
        DocumentStatus.UnderReview => StatusDisplayType.Processing,
        DocumentStatus.Approved => StatusDisplayType.Success,
        DocumentStatus.Rejected => StatusDisplayType.Error,
        DocumentStatus.RequiresReupload => StatusDisplayType.Warning,
        _ => StatusDisplayType.Neutral
    };

    partial void OnStatusChanged(DocumentStatus value)
    {
        OnPropertyChanged(nameof(StatusTitle));
        OnPropertyChanged(nameof(StatusDisplayType));
    }

    [ObservableProperty]
    private FileResult? frontFile;

    [ObservableProperty]
    private byte[]? frontContent;

    [ObservableProperty]
    private string? frontLocalPath;

    [ObservableProperty]
    private string? frontFileName;

    [ObservableProperty]
    private string? frontFileSize;

    [ObservableProperty]
    private ImageSource? frontPreview;

    [ObservableProperty]
    private string? frontError;

    [ObservableProperty]
    private bool hasFrontFile;

    [ObservableProperty]
    private bool isFrontUploaded;

    #endregion

    #region Back

    [ObservableProperty]
    private FileResult? backFile;

    [ObservableProperty]
    private byte[]? backContent;

    [ObservableProperty]
    private string? backLocalPath;

    [ObservableProperty]
    private string? backFileName;

    [ObservableProperty]
    private string? backFileSize;

    [ObservableProperty]
    private ImageSource? backPreview;

    [ObservableProperty]
    private string? backError;

    [ObservableProperty]
    private bool hasBackFile;

    [ObservableProperty]
    private bool isBackUploaded;

    #endregion

    #region Selfie

    [ObservableProperty]
    private FileResult? selfieFile;

    [ObservableProperty]
    private byte[]? selfieContent;

    [ObservableProperty]
    private string? selfieLocalPath;

    [ObservableProperty]
    private string? selfieFileName;

    [ObservableProperty]
    private string? selfieFileSize;

    [ObservableProperty]
    private ImageSource? selfiePreview;

    [ObservableProperty]
    private string? selfieError;

    [ObservableProperty]
    private bool hasSelfieFile;

    [ObservableProperty]
    private bool isSelfieUploaded;

    #endregion

    #region File Management

    public void SetFile(
        string type,
        FileResult file,
        byte[] content,
        string localPath,
        ImageSource? preview)
    {
        var sizeText = FormatFileSize(content.Length);

        switch (type.ToLowerInvariant())
        {
            case "front":
                FrontFile = file;
                FrontContent = content;
                FrontLocalPath = localPath;
                FrontFileName = file.FileName;
                FrontFileSize = sizeText;
                FrontPreview = preview;
                FrontError = null;
                HasFrontFile = true;
                IsFrontUploaded = false;
                break;

            case "back":
                BackFile = file;
                BackContent = content;
                BackLocalPath = localPath;
                BackFileName = file.FileName;
                BackFileSize = sizeText;
                BackPreview = preview;
                BackError = null;
                HasBackFile = true;
                IsBackUploaded = false;
                break;

            case "selfie":
                SelfieFile = file;
                SelfieContent = content;
                SelfieLocalPath = localPath;
                SelfieFileName = file.FileName;
                SelfieFileSize = sizeText;
                SelfiePreview = preview;
                SelfieError = null;
                HasSelfieFile = true;
                IsSelfieUploaded = false;
                break;
        }
    }

    public void RemoveFile(string type)
    {
        switch (type.ToLowerInvariant())
        {
            case "front":
                FrontFile = null;
                FrontContent = null;
                FrontLocalPath = null;
                FrontFileName = null;
                FrontFileSize = null;
                FrontPreview = null;
                FrontError = null;
                HasFrontFile = false;
                IsFrontUploaded = false;
                break;

            case "back":
                BackFile = null;
                BackContent = null;
                BackLocalPath = null;
                BackFileName = null;
                BackFileSize = null;
                BackPreview = null;
                BackError = null;
                HasBackFile = false;
                IsBackUploaded = false;
                break;

            case "selfie":
                SelfieFile = null;
                SelfieContent = null;
                SelfieLocalPath = null;
                SelfieFileName = null;
                SelfieFileSize = null;
                SelfiePreview = null;
                SelfieError = null;
                HasSelfieFile = false;
                IsSelfieUploaded = false;
                break;
        }
    }

    public string? GetLocalPath(string type)
    {
        return type.ToLowerInvariant() switch
        {
            "front" => FrontLocalPath,
            "back" => BackLocalPath,
            "selfie" => SelfieLocalPath,
            _ => null
        };
    }

    public void SetError(string type, string message)
    {
        switch (type.ToLowerInvariant())
        {
            case "front":
                FrontError = message;
                break;

            case "back":
                BackError = message;
                break;

            case "selfie":
                SelfieError = message;
                break;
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
