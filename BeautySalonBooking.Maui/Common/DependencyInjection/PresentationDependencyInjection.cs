using BeautySalonBooking.Contracts.Authentication.Services;
using BeautySalonBooking.Maui.Common.Interfaces;
using BeautySalonBooking.Maui.Common.Services;
using BeautySalonBooking.Maui.Components.Popups;
using BeautySalonBooking.Maui.Features.Appointment.ViewModels;
using BeautySalonBooking.Maui.Features.Appointment.Views;
using BeautySalonBooking.Maui.Features.Auth.Services;
using BeautySalonBooking.Maui.Features.Auth.Validators;
using BeautySalonBooking.Maui.Features.Auth.ViewModels;
using BeautySalonBooking.Maui.Features.Auth.Views;
using BeautySalonBooking.Maui.Features.Booking.Services;
using BeautySalonBooking.Maui.Features.Booking.ViewModels;
using BeautySalonBooking.Maui.Features.Booking.Views;
using BeautySalonBooking.Maui.Features.Category.Cache;
using BeautySalonBooking.Maui.Features.Home.ViewModels;
using BeautySalonBooking.Maui.Features.Home.Views;
using BeautySalonBooking.Maui.Features.Main.ViewModels;
using BeautySalonBooking.Maui.Features.Main.Views;
using BeautySalonBooking.Maui.Features.Panels.RoleSelection.ViewModels;
using BeautySalonBooking.Maui.Features.Panels.RoleSelection.Views;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;
using BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Views;
using BeautySalonBooking.Maui.Features.Profile.Services;
using BeautySalonBooking.Maui.Features.Profile.ViewModels;
using BeautySalonBooking.Maui.Features.Profile.Views;
using BeautySalonBooking.Maui.Features.Service.Cache;
using BeautySalonBooking.Maui.Features.Splash.ViewModels;
using BeautySalonBooking.Maui.Features.Splash.Views;
using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.ViewModels;
using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Views;
using CommunityToolkit.Maui;

namespace BeautySalonBooking.Maui.Common.DependencyInjection;

public static class PresentationDependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddTransient<SplashPage>();
        services.AddTransient<SplashViewModel>();

        services.AddTransient<OnboardingPage>();

        services.AddTransient<LoginPage>();
        services.AddTransient<LoginViewModel>();

        services.AddTransient<OtpPage>();
        services.AddTransient<OtpViewModel>();

        services.AddTransient<RegisterPage>();
        services.AddTransient<RegisterViewModel>();

        services.AddTransient<HomeView>();
        services.AddTransient<HomeViewModel>();

        services.AddTransient<RegistrationSuccessPage>();
        services.AddTransient<RegistrationSuccessViewModel>();

        services.AddTransient<AppointmentsView>();
        services.AddTransient<AppointmentsViewModel>();

        services.AddTransient<ProfileView>();
        services.AddTransient<ProfileViewModel>();

        services.AddTransient<ServiceSelectionPage>();
        services.AddTransient<ServiceSelectionViewModel>();

        services.AddTransient<BranchSelectionPage>();
        services.AddTransient<BranchSelectionViewModel>();

        services.AddTransient<StylistSelectionPage>();
        services.AddTransient<StylistSelectionViewModel>();

        services.AddTransient<DateTimeSelectionPage>();
        services.AddTransient<DateTimeSelectionViewModel>();

        services.AddTransient<ConfirmationPage>();
        services.AddTransient<ConfirmationViewModel>();

        services.AddTransient<SuccessPage>();
        services.AddTransient<SuccessViewModel>();

        services.AddTransient<EditProfile>();
        services.AddTransient<EditProfileViewModel>();

        services.AddTransient<ChangeMobilePage>();
        services.AddTransient<ChangeMobileViewModel>();

        services.AddTransient<SecurityPage>();
        services.AddTransient<SecurityViewModel>();

        services.AddTransient<NotificationSettingsPage>();
        services.AddTransient<NotificationSettingsViewModel>();

        services.AddTransient<PrivacyPage>();
        services.AddTransient<PrivacyViewModel>();

        services.AddTransient<DeleteAccountPage>();
        services.AddTransient<DeleteAccountViewModel>();

        services.AddTransient<UpgradeAccountPage>();
        services.AddTransient<UpgradeAccountViewModel>();

        services.AddTransient<RegistrationWizardPage>();
        services.AddTransient<RegistrationWizardViewModel>();

        services.AddTransient<PersonalInformationView>();
        services.AddTransient<IdentityVerificationView>();

        services.AddTransient<UpgradeResultPage>();
        services.AddTransient<UpgradeResultViewModel>();

        services.AddTransient<RoleSelectionPage>();
        services.AddTransient<RoleSelectionViewModel>();

        // PANELS
        services.AddTransient<WorkspacePage>();
        services.AddTransient<WorkspaceViewModel>();
        services.AddTransient<IWorkspaceSectionFactory, WorkspaceSectionFactory>();

        services.AddTransient<ManagerDashboardViewModel>();
        services.AddTransient<ManagerBranchesViewModel>();
        services.AddTransient<ManagerRequestsViewModel>();
        services.AddTransient<ManagerAppointmentsViewModel>();
        services.AddTransient<ManagerStaffViewModel>();
        services.AddTransient<ManagerServicesViewModel>();
        services.AddTransient<ManagerScheduleViewModel>();
        services.AddTransient<ManagerOrganizationViewModel>();
        services.AddTransient<ManagerContentViewModel>();
        services.AddTransient<ManagerCustomersViewModel>();
        services.AddTransient<ManagerReportsViewModel>();
        services.AddTransient<ManagerNotificationsViewModel>();

        services.AddTransient<SettingsViewModel>();

        services.AddTransient<BeauticianDashboardViewModel>();
        services.AddTransient<BeauticianBranchesViewModel>();
        services.AddTransient<BeauticianScheduleViewModel>();
        services.AddTransient<BeauticianRequestsViewModel>();
        services.AddTransient<BeauticianAppointmentsViewModel>();
        services.AddTransient<BeauticianSkillsViewModel>();
        services.AddTransient<BeauticianProfileViewModel>();
        services.AddTransient<BeauticianNotificationsViewModel>();

        services.AddSingleton<ActiveRoleService>();
        services.AddSingleton<MainPage>();
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IDialogService, DialogService>();
        services.AddSingleton<IViewService, ViewService>();
        services.AddSingleton<ICategoryCache, MemoryCategoryCache>();
        services.AddSingleton<IServiceCache, MemoryServiceCache>();
        services.AddSingleton<IBookingSelectionState, BookingSelectionState>();
        services.AddSingleton<IBookingResultState, BookingResultState>();
        services.AddSingleton<IAuthSessionService, AuthSessionService>();
        services.AddSingleton<IUserContext, UserContext>();
        services.AddSingleton<IProfileDemoService, ProfileDemoService>();
        services.AddSingleton<AuthValidator>();
        services.AddSingleton<IConfirmationPopupService, ConfirmationPopupService>();
        services.AddSingleton<IDashboardService, DashboardDemoService>();

        return services;
    }
}