namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Beautician;

public class BeauticianNotificationModel
{
    public long Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public bool IsRead { get; set; }

    public string TypeTitle => Type switch
    {
        "Appointment" => "نوبت",
        "Collaboration" => "همکاری",
        "System" => "سیستم",
        _ => "عمومی"
    };

    public string ReadStatusTitle => IsRead ? "خوانده‌شده" : "جدید";
}
