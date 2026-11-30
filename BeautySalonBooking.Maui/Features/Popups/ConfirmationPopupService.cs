using CommunityToolkit.Maui.Views;

namespace BeautySalonBooking.Maui.Components.Popups;

public sealed class ConfirmationPopupService : IConfirmationPopupService
{
    public async Task<bool> ShowAsync(ConfirmationPopupOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var page = Shell.Current
            ?? throw new InvalidOperationException(
                "Shell is not available.");

        var popup = new ConfirmationPopup(options);

        var result = await page.ShowPopupAsync(popup);

        return result is true;
    }
}