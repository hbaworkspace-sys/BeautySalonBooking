
namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Manager;

public class ManagerServiceModel
{
    public long BranchServiceId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string CategoryTitle { get; set; } = string.Empty;
    public string BranchTitle { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }
    public bool IsActive { get; set; }

    public string StatusTitle => IsActive ? "قابل رزرو" : "غیرفعال";
    public string DurationDisplay => $"{DurationMinutes} دقیقه";
    public string PriceDisplay => $"{Price:N0} تومان";
}
