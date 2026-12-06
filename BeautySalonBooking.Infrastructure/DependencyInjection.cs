using BeautySalonBooking.Domain.AppointmentAggregate.Queries;
using BeautySalonBooking.Domain.AppointmentAggregate.Repositories;
using BeautySalonBooking.Domain.Base.Repositories;
using BeautySalonBooking.Domain.Base.UnitOfWork;
using BeautySalonBooking.Domain.BranchAggregate.Repositories;
using BeautySalonBooking.Domain.CategoryAggregate.Repositories;
using BeautySalonBooking.Domain.GeographyAggregate.Repositories;
using BeautySalonBooking.Domain.Identity.AuthenticationAggregate.Repositories;
using BeautySalonBooking.Domain.OrganizationAggregate.Repositories;
using BeautySalonBooking.Domain.PersonAggregate.Repositories;
using BeautySalonBooking.Domain.Repositories;
using BeautySalonBooking.Domain.RequestAggregate.Repositories;
using BeautySalonBooking.Domain.SchedulingAggregate.Queries;
using BeautySalonBooking.Domain.SchedulingAggregate.Repositories;
using BeautySalonBooking.Domain.ServiceAggregate.Entities;
using BeautySalonBooking.Domain.ServiceAggregate.Repositories;
using BeautySalonBooking.Domain.ServiceProviderAggregate.Repositories;
using BeautySalonBooking.Infrastructure.Persistence.Queries;
using BeautySalonBooking.Infrastructure.Persistence.Repositories;
using BeautySalonBooking.Infrastructure.Persistence.Repositories.Identity;
using Microsoft.Extensions.DependencyInjection;


namespace BeautySalonBooking.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<,>), typeof(Repository<,>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IOtpRepository, OtpRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserRoleRepository, UserRoleRepository>();
        services.AddScoped<IPersonRepository, PersonRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IServiceRepository, ServiceRepository>();
        services.AddScoped<IBranchServiceRepository, BranchServiceRepository>();
        services.AddScoped<IBranchMemberRepository, BranchMemberRepository>();
        services.AddScoped<IOrganizationRepository, OrganizationRepository>();
        services.AddScoped<IBranchRoleRepository, BranchRoleRepository>();
        services.AddScoped<IBranchMemberServiceRepository, BranchMemberServiceRepository>();

        // Repositories
        services.AddScoped<IBranchScheduleRepository, BranchScheduleRepository>();
        services.AddScoped<IBranchWorkingHourRepository, BranchWorkingHourRepository>();
        services.AddScoped<IBranchHolidayRepository, BranchHolidayRepository>();
        services.AddScoped<IBranchMemberScheduleRepository, BranchMemberScheduleRepository>();
        services.AddScoped<IWorkingShiftRepository, WorkingShiftRepository>();
        services.AddScoped<IScheduleExceptionRepository, ScheduleExceptionRepository>();
        services.AddScoped<ITimeOffRepository, TimeOffRepository>();
        services.AddScoped<IRegionRepository, RegionRepository>();
        services.AddScoped<IServiceProviderProfileRepository, ServiceProviderProfileRepository>();
        services.AddScoped<IServiceProviderBranchRequestRepository, ServiceProviderBranchRequestRepository>();



        services.AddScoped<IBookingAvailabilityQuery, BookingAvailabilityQuery>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<IAppointmentQuery, AppointmentQuery>();
        return services;
    }
}