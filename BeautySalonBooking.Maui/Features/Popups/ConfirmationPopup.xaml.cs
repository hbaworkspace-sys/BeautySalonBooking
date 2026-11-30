using CommunityToolkit.Maui.Views;

namespace BeautySalonBooking.Maui.Components.Popups;

public partial class ConfirmationPopup : Popup
{
    public ConfirmationPopup(ConfirmationPopupOptions options)
    {
        InitializeComponent();

        BindingContext = options;

        CanBeDismissedByTappingOutsideOfPopup = true;

        var displayInfo = DeviceDisplay.MainDisplayInfo;

        var screenWidth = displayInfo.Width / displayInfo.Density;
        var screenHeight = displayInfo.Height / displayInfo.Density;

        var popupWidth = Math.Min(screenWidth - 24, 480);
        var popupHeight = Math.Min(screenHeight * 0.62, 470);

        Size = new Size(popupWidth, popupHeight);

        SheetBorder.TranslationY = popupHeight;
        SheetBorder.Opacity = 0;
    }

    private async void OnSheetLoaded(object? sender, EventArgs e)
    {
        await Task.WhenAll(
            SheetBorder.TranslateTo(
                0, 0, 350, Easing.CubicOut),

            SheetBorder.FadeTo(
                1, 250, Easing.CubicOut));
    }

    private async void OnConfirmClicked(object? sender, EventArgs e)
    {
        await CloseAsync(true);
    }

    private async void OnCancelClicked(object? sender, EventArgs e)
    {
        await CloseAsync(false);
    }
}
