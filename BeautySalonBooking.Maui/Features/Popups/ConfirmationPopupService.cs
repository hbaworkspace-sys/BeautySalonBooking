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

        // نمایش Popup تا زمان بسته شدن آن
        await page.ShowPopupAsync(popup);

        // اگر Popup با لمس بیرون بسته شده باشد،
        // نتیجه false ثبت می‌شود.
        popup.SetCancelledIfNoResult();

        return await popup.ResultTask;
    }
}