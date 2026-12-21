
namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Manager;

public class ManagerContentModel
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Caption { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int ViewCount { get; set; }

    public string TypeTitle => Type switch
    {
        "Post" => "مطلب",
        "Promotion" => "پیشنهاد ویژه",
        "Story" => "استوری",
        _ => "محتوا"
    };

    public string StatusTitle => Status switch
    {
        "Published" => "منتشرشده",
        "Draft" => "پیش‌نویس",
        "Scheduled" => "زمان‌بندی‌شده",
        "Expired" => "منقضی‌شده",
        _ => "نامشخص"
    };
}
