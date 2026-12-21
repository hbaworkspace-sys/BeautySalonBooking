using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Beautician;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Common;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Manager;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Services;

public interface IDashboardService
{
    Task<ManagerDashboardModel> GetManagerDashboardAsync(
        CancellationToken cancellationToken = default);

    Task<BeauticianDashboardModel> GetBeauticianDashboardAsync(
        CancellationToken cancellationToken = default);


    Task<IReadOnlyList<BeauticianJoinRequestModel>>
        GetBeauticianRequestsAsync(
            CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DashboardAppointmentModel>>
        GetBeauticianAppointmentsAsync(
            CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BeauticianSkillModel>>
        GetBeauticianSkillsAsync(
            CancellationToken cancellationToken = default);

    Task<BeauticianProfileModel>
        GetBeauticianProfileAsync(
            CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BeauticianNotificationModel>>
        GetBeauticianNotificationsAsync(
            CancellationToken cancellationToken = default);


    Task<IReadOnlyList<DashboardAppointmentModel>>
        GetManagerAppointmentsAsync(
            CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ManagerStaffModel>>
        GetManagerStaffAsync(
            CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ManagerServiceModel>>
        GetManagerServicesAsync(
            CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ManagerScheduleModel>>
        GetManagerScheduleAsync(
            CancellationToken cancellationToken = default);



    Task<ManagerOrganizationModel>
        GetManagerOrganizationAsync(
            CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ManagerContentModel>>
        GetManagerContentAsync(
            CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ManagerCustomerModel>>
        GetManagerCustomersAsync(
            CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ManagerReportModel>>
        GetManagerReportsAsync(
            CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ManagerNotificationModel>>
        GetManagerNotificationsAsync(
            CancellationToken cancellationToken = default);


}
