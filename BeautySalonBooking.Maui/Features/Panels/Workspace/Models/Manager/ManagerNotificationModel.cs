
namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Manager;

public class ManagerNotificationModel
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
        "Staff" => "پرسنل",
        "Content" => "محتوا",
        "System" => "سیستم",
        _ => "عمومی"
    };

    public string ReadStatusTitle => IsRead ? "خوانده‌شده" : "جدید";
}
