using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Common;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Manager;

public sealed class ManagerDashboardModel
{
    public IReadOnlyList<DashboardMetricModel> Metrics { get; init; }
        = Array.Empty<DashboardMetricModel>();

    public IReadOnlyList<ManagerBranchSummaryModel> Branches { get; init; }
        = Array.Empty<ManagerBranchSummaryModel>();

    public IReadOnlyList<ManagerJoinRequestModel> PendingJoinRequests { get; init; }
        = Array.Empty<ManagerJoinRequestModel>();

    public IReadOnlyList<DashboardAppointmentModel> TodayAppointments { get; init; }
        = Array.Empty<DashboardAppointmentModel>();
}