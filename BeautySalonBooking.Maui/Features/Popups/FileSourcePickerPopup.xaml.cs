using CommunityToolkit.Maui.Views;

namespace BeautySalonBooking.Maui.Features.Popups;

public partial class FileSourcePickerPopup : Popup
{
    public FileSourcePickerPopup()
    {
        InitializeComponent();

        CanBeDismissedByTappingOutsideOfPopup = true;

        var displayInfo = DeviceDisplay.MainDisplayInfo;
        var screenWidth = displayInfo.Width / displayInfo.Density;

        var popupWidth = Math.Min(screenWidth - 24, 480);

        Size = new Size(popupWidth, 285);
    }

    private async void OnCameraTapped(object? sender, TappedEventArgs e)
    {
        await CloseAsync(FileSelectionSource.Camera);
    }

    private async void OnGalleryTapped(object? sender, TappedEventArgs e)
    {
        await CloseAsync(FileSelectionSource.Gallery);
    }

    private async void OnFileTapped(object? sender, TappedEventArgs e)
    {
        await CloseAsync(FileSelectionSource.File);
    }

    private async void OnCloseTapped(object? sender, TappedEventArgs e)
    {
        await CloseAsync();
    }
}

public enum FileSelectionSource
{
    Camera,
    Gallery,
    File
}
