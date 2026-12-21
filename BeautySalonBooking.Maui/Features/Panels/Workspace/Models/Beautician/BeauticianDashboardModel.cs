using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Common;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Beautician;

public sealed class BeauticianDashboardModel
{
    public IReadOnlyList<DashboardMetricModel> Metrics { get; init; }
        = Array.Empty<DashboardMetricModel>();

    public IReadOnlyList<DashboardAppointmentModel> TodayAppointments { get; init; }
        = Array.Empty<DashboardAppointmentModel>();

    public IReadOnlyList<BeauticianScheduleModel> TodaySchedule { get; init; }
        = Array.Empty<BeauticianScheduleModel>();

    public IReadOnlyList<BeauticianScheduleModel> WeeklySchedule { get; init; }
        = Array.Empty<BeauticianScheduleModel>();

    public IReadOnlyList<BeauticianBranchModel> Branches { get; init; }
        = Array.Empty<BeauticianBranchModel>();
}