using BeautySalonBooking.Maui.Common.Interfaces;
using BeautySalonBooking.Maui.Features.Main.Models;
using BeautySalonBooking.Maui.Features.Popups;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BeautySalonBooking.Maui.Features.Profile.ViewModels;

public partial class EditProfileViewModel :
    ObservableObject
{
    private readonly INavigationService _navigationService;
    public EditProfileViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;
    }

    [ObservableProperty]
    private ImageSource? profileImage;

    [RelayCommand]
    private async Task ChangeImageAsync()
    {
        var popup = new FileSourcePickerPopup();

        object? result = await Shell.Current.ShowPopupAsync(popup);

        if (result is not FileSelectionSource source)
            return;

        FileResult? selectedFile = null;

        switch (source)
        {
            case FileSelectionSource.Camera:
                selectedFile = await MediaPicker.Default.CapturePhotoAsync();
                break;

            case FileSelectionSource.Gallery:
                selectedFile = await MediaPicker.Default.PickPhotoAsync();
                break;

            case FileSelectionSource.File:

                var file = await FilePicker.Default.PickAsync(
                    new PickOptions
                    {
                        PickerTitle = "انتخاب تصویر",
                        FileTypes = FilePickerFileType.Images
                    });

                selectedFile = file;
                break;
        }

        if (selectedFile is null)
            return;

        ProfileImage = ImageSource.FromFile(selectedFile.FullPath);
    }

    [RelayCommand]
    private Task GoBackAsync()
    {
        return _navigationService.GoToMainAsync(MainTab.Profile);
    }
}
