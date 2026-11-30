namespace BeautySalonBooking.Maui.Components.Popups;

public interface IConfirmationPopupService
{
    Task<bool> ShowAsync(ConfirmationPopupOptions options);
}