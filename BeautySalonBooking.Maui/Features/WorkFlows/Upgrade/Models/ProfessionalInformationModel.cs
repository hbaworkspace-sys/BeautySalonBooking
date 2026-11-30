using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.ViewModels;

public partial class ProfessionalInformationModel : ObservableObject
{
    [ObservableProperty]
    private string? displayName;

    [ObservableProperty]
    private string? biography;

    [ObservableProperty]
    private string? yearsOfExperience;

    #region Profile Photo

    [ObservableProperty]
    private FileResult? profilePhotoFile;

    [ObservableProperty]
    private string? profilePhotoFileName;

    [ObservableProperty]
    private byte[]? profilePhotoContent;

    [ObservableProperty]
    private string? profilePhotoLocalPath;

    [ObservableProperty]
    private ImageSource? profilePhotoPreview;

    public bool HasProfilePhoto => ProfilePhotoPreview is not null;

    partial void OnProfilePhotoPreviewChanged(ImageSource? value)
    {
        OnPropertyChanged(nameof(HasProfilePhoto));
    }

    #endregion

    public ObservableCollection<ProfessionalCertificateModel> Certificates { get; } = [];
}