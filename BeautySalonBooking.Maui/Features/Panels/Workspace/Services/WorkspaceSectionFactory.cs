using BeautySalonBooking.Maui.Features.Panels.Workspace.Sections;
using BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Services;

public class WorkspaceSectionFactory : IWorkspaceSectionFactory
{
    private readonly IServiceProvider _serviceProvider;

    private readonly Dictionary<string, ContentView> _sections = new();

    public WorkspaceSectionFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public ContentView GetOrCreate(bool isOwner, string sectionKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sectionKey);

        var cacheKey = $"{(isOwner ? "Owner" : "Beautician")}:{sectionKey}";

        if (_sections.TryGetValue(cacheKey, out var existingView))
            return existingView;

        var view = CreateSectionView(isOwner, sectionKey);

        _sections[cacheKey] = view;

        return view;
    }

    private ContentView CreateSectionView(bool isOwner, string sectionKey)
    {
        if (isOwner)
        {
            return sectionKey switch
            {
                "overview" => new ManagerDashboardView(
                    _serviceProvider.GetRequiredService<ManagerDashboardViewModel>()),

                "branches" => new ManagerBranchesView(
                    _serviceProvider.GetRequiredService<ManagerBranchesViewModel>()),

                "requests" => new ManagerRequestsView(
                    _serviceProvider.GetRequiredService<ManagerRequestsViewModel>()),

                "appointments" => new ManagerAppointmentsView(
                    _serviceProvider.GetRequiredService<ManagerAppointmentsViewModel>()),

                "staff" => new ManagerStaffView(
                    _serviceProvider.GetRequiredService<ManagerStaffViewModel>()),

                "services" => new ManagerServicesView(
                    _serviceProvider.GetRequiredService<ManagerServicesViewModel>()),

                "schedule" => new ManagerScheduleView(
                    _serviceProvider.GetRequiredService<ManagerScheduleViewModel>()),

                "organization" => new OrganizationView(
                    _serviceProvider.GetRequiredService<ManagerOrganizationViewModel>()),

                "content" => new ContentManagementView(
                    _serviceProvider.GetRequiredService<ManagerContentViewModel>()),

                "customers" => new CustomersView(
                    _serviceProvider.GetRequiredService<ManagerCustomersViewModel>()),

                "reports" => new ReportsView(
                    _serviceProvider.GetRequiredService<ManagerReportsViewModel>()),

                "notifications" => new NotificationsView(
                    _serviceProvider.GetRequiredService<ManagerNotificationsViewModel>()),

                "settings" => new SettingsView(
                    _serviceProvider.GetRequiredService<SettingsViewModel>(), true),

                _ => new ManagerDashboardView(
                    _serviceProvider.GetRequiredService<ManagerDashboardViewModel>())
            };
        }

        return sectionKey switch
        {
            "overview" => new BeauticianDashboardView(
                _serviceProvider.GetRequiredService<BeauticianDashboardViewModel>()),

            "mybranches" => new BeauticianBranchesView(
                _serviceProvider.GetRequiredService<BeauticianBranchesViewModel>()),

            "availability" => new BeauticianScheduleView(
                _serviceProvider.GetRequiredService<BeauticianScheduleViewModel>()),

            "collaboration" => new BeauticianRequestsView(
                _serviceProvider.GetRequiredService<BeauticianRequestsViewModel>()),

            "appointments" => new BeauticianAppointmentsView(
                _serviceProvider.GetRequiredService<BeauticianAppointmentsViewModel>()),

            "skills" => new BeauticianSkillsView(
                _serviceProvider.GetRequiredService<BeauticianSkillsViewModel>()),

            "profile" => new BeauticianProfileView(
                _serviceProvider.GetRequiredService<BeauticianProfileViewModel>()),

            "notifications" => new BeauticianNotificationsView(
                _serviceProvider.GetRequiredService<BeauticianNotificationsViewModel>()),

            "settings" => new SettingsView(
                _serviceProvider.GetRequiredService<SettingsViewModel>(), false),

            _ => new BeauticianDashboardView(
                _serviceProvider.GetRequiredService<BeauticianDashboardViewModel>())
        };
    }
}