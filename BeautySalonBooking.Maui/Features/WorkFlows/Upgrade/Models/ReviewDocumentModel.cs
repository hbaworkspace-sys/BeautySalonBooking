
using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

public partial class ReviewDocumentModel : ObservableObject
{
    [ObservableProperty]
    private string documentType = string.Empty;

    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private bool isUploaded;

    [ObservableProperty]
    private bool isRequired = true;

    public string StatusText =>
        IsUploaded ? "افزوده شد" : "افزودن مدرک";

    partial void OnIsUploadedChanged(bool value)
    {
        OnPropertyChanged(nameof(StatusText));
    }
}
