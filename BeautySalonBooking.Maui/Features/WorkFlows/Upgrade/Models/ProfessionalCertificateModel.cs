using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

public partial class ProfessionalCertificateModel : ObservableObject
{
    [ObservableProperty]
    private FileResult? file;

    [ObservableProperty]
    private string? fileName;

    [ObservableProperty]
    private string? fileSizeText;

    [ObservableProperty]
    private byte[]? content;

    [ObservableProperty]
    private string? localPath;

    [ObservableProperty]
    private ImageSource? previewSource;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool hasFile;

    [ObservableProperty]
    private string? fileTypeText;

    [ObservableProperty]
    private bool isUploaded;
}

