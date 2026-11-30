namespace BeautySalonBooking.Maui.Components.Popups;

public sealed class ConfirmationPopupOptions
{
    public string Title { get; set; } = "آیا مطمئن هستید؟";

    public string Description { get; set; } =
        "آیا از انجام این عملیات اطمینان دارید؟";

    public string Icon { get; set; } = "help_outline";

    public string IconColor { get; set; } = "#76534B";

    public string IconBackgroundColor { get; set; } = "#F7F0ED";

    public bool ShowInfo { get; set; }

    public string InfoIcon { get; set; } = "info";

    public string InfoTitle { get; set; } = string.Empty;

    public string InfoDescription { get; set; } = string.Empty;

    public string ConfirmText { get; set; } = "تأیید";

    public string CancelText { get; set; } = "انصراف";

    public string ConfirmColor { get; set; } = "#76534B";

    public string ConfirmTextColor { get; set; } = "#FFFFFF";
}