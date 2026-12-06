
using BeautySalonBooking.Domain.RequestAggregate.Entities;
using BeautySalonBooking.Infrastructure.Persistence.Configurations.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeautySalonBooking.Infrastructure.Persistence.Configurations;

public sealed class ServiceProviderBranchRequestServiceConfiguration
    : IEntityTypeConfiguration<ServiceProviderBranchRequestService>
{
    public void Configure(
        EntityTypeBuilder<ServiceProviderBranchRequestService> builder)
    {
        builder.ToTable("SERVICE_PROVIDER_BRANCH_REQUEST_SERVICES", "REQ");

        builder.ConfigureAuditableEntity<ServiceProviderBranchRequestService, long>();

        builder.HasOne(x => x.BranchRequest)
            .WithMany(x => x.Services)
            .HasForeignKey(x => x.BranchRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.BranchService)
            .WithMany()
            .HasForeignKey(x => x.BranchServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.BranchRequestId,
            x.BranchServiceId
        }).IsUnique();
    }
}
