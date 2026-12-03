using CommunityToolkit.Maui.Views;

namespace BeautySalonBooking.Maui.Components.Popups;

public partial class ConfirmationPopup : Popup
{
    private readonly TaskCompletionSource<bool> _resultSource =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    public Task<bool> ResultTask => _resultSource.Task;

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
            SheetBorder.TranslateTo(0, 0, 350, Easing.CubicOut),
            SheetBorder.FadeTo(1, 250, Easing.CubicOut));
    }

    private async void OnConfirmClicked(object? sender, EventArgs e)
    {
        _resultSource.TrySetResult(true);
        await CloseAsync();
    }

    private async void OnCancelClicked(object? sender, EventArgs e)
    {
        _resultSource.TrySetResult(false);
        await CloseAsync();
    }

    public void SetCancelledIfNoResult()
    {
        _resultSource.TrySetResult(false);
    }
}