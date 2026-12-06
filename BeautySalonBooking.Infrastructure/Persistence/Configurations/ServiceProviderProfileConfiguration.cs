using BeautySalonBooking.Domain.ServiceProviderAggregate.Entities;
using BeautySalonBooking.Infrastructure.Persistence.Configurations.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeautySalonBooking.Infrastructure.Persistence.Configurations;

public sealed class ServiceProviderProfileConfiguration
    : IEntityTypeConfiguration<ServiceProviderProfile>
{
    public void Configure(EntityTypeBuilder<ServiceProviderProfile> builder)
    {
        builder.ToTable("SERVICE_PROVIDER_PROFILES", "GT");

        builder.ConfigureAuditableEntity<ServiceProviderProfile, long>();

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

        builder.Property(x => x.SourceRequestId)
            .IsRequired();

        // هر User فقط یک پروفایل تخصصی دارد.
        builder.HasOne(x => x.User)
            .WithOne(x => x.ServiceProviderProfile)
            .HasForeignKey<ServiceProviderProfile>(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // از ایجاد پروفایل تکراری برای یک درخواست جلوگیری می‌کند.
        builder.HasIndex(x => x.UserId)
            .IsUnique();

        builder.HasIndex(x => x.SourceRequestId)
            .IsUnique();
    }
}