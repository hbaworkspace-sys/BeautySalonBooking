using BeautySalonBooking.Contracts.Common.Enums;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

public partial class RequiredDocumentModel : ObservableObject
{
    [ObservableProperty]
    private int id;

    [ObservableProperty]
    private int documentTypeId;

    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private bool isRequired;

    [ObservableProperty]
    private int displayOrder;

    [ObservableProperty]
    private FileResult? selectedFile;

    [ObservableProperty]
    private byte[]? fileContent;

    [ObservableProperty]
    private string? fileName;

    [ObservableProperty]
    private string? contentType;

    [ObservableProperty]
    private string? localPath;

    [ObservableProperty]
    private ImageSource? preview;

    [ObservableProperty]
    private string? fileSizeText;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private bool hasFile;

    [ObservableProperty]
    private RequestDocumentSection section;

    public string RequiredText =>
        IsRequired ? "الزامی" : "اختیاری";

    public void SetFile(
        FileResult file,
        byte[] content,
        string localPath,
        ImageSource? preview,
        string contentType)
    {
        SelectedFile = file;
        FileContent = content;
        LocalPath = localPath;
        Preview = preview;
        ContentType = contentType;

        FileName = file.FileName;
        FileSizeText = FormatFileSize(content.Length);

        HasFile = true;
        ErrorMessage = null;
    }

    public void ClearFile()
    {
        SelectedFile = null;
        FileContent = null;
        LocalPath = null;
        Preview = null;
        ContentType = null;
        FileName = null;
        FileSizeText = null;

        HasFile = false;
        ErrorMessage = null;
    }


    private static string FormatFileSize(long bytes)
    {
        return bytes < 1024 * 1024
            ? $"{bytes / 1024d:0.##} KB"
            : $"{bytes / (1024d * 1024d):0.##} MB";
    }
}