
namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Manager;

public class ManagerCustomerModel
{
    public long CustomerId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public int AppointmentCount { get; set; }
    public DateTime? LastAppointmentAt { get; set; }
    public decimal TotalSpent { get; set; }

    public string LastAppointmentDisplay =>
        LastAppointmentAt?.ToString("yyyy/MM/dd") ?? "بدون نوبت";

    public string TotalSpentDisplay => $"{TotalSpent:N0} تومان";
}
