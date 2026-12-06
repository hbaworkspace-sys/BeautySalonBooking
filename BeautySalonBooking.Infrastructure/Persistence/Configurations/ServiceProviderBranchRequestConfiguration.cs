
using BeautySalonBooking.Domain.RequestAggregate.Entities;
using BeautySalonBooking.Infrastructure.Persistence.Configurations.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeautySalonBooking.Infrastructure.Persistence.Configurations;

public sealed class ServiceProviderBranchRequestConfiguration
    : IEntityTypeConfiguration<ServiceProviderBranchRequest>
{
    public void Configure(
        EntityTypeBuilder<ServiceProviderBranchRequest> builder)
    {
        builder.ToTable("SERVICE_PROVIDER_BRANCH_REQUESTS", "REQ");

        builder.ConfigureAuditableEntity<ServiceProviderBranchRequest, long>();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.ReviewDescription)
            .HasMaxLength(1000);

        builder.HasOne(x => x.Request)
            .WithMany(x => x.ServiceProviderBranchRequests)
            .HasForeignKey(x => x.RequestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Branch)
            .WithMany()
            .HasForeignKey(x => x.BranchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Reviewer)
            .WithMany()
            .HasForeignKey(x => x.ReviewedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.RequestId,
            x.BranchId
        }).IsUnique();
    }
}
