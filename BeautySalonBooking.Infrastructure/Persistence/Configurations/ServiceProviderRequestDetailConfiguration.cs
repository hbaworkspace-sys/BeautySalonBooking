
using BeautySalonBooking.Domain.RequestAggregate.Entities;
using BeautySalonBooking.Infrastructure.Persistence.Configurations.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeautySalonBooking.Infrastructure.Persistence.Configurations;

public sealed class ServiceProviderRequestDetailConfiguration
    : IEntityTypeConfiguration<ServiceProviderRequestDetail>
{
    public void Configure(
        EntityTypeBuilder<ServiceProviderRequestDetail> builder)
    {
        builder.ToTable("SERVICE_PROVIDER_REQUEST_DETAILS", "REQ");

        builder.ConfigureAuditableEntity<ServiceProviderRequestDetail, long>();

        builder.Property(x => x.DisplayName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Biography)
            .HasMaxLength(2000);

        builder.Property(x => x.Instagram)
            .HasMaxLength(100);

        builder.Property(x => x.Website)
            .HasMaxLength(200);

        builder.Property(x => x.AdditionalInfo)
            .HasMaxLength(2000);

        builder.HasOne(x => x.Request)
            .WithOne(x => x.ServiceProviderRequestDetail)
            .HasForeignKey<ServiceProviderRequestDetail>(x => x.RequestId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
