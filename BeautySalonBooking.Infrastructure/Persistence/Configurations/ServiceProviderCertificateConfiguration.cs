using BeautySalonBooking.Domain.ServiceProviderAggregate.Entities;
using BeautySalonBooking.Infrastructure.Persistence.Configurations.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeautySalonBooking.Infrastructure.Persistence.Configurations;

public sealed class ServiceProviderCertificateConfiguration
    : IEntityTypeConfiguration<ServiceProviderCertificate>
{
    public void Configure(
        EntityTypeBuilder<ServiceProviderCertificate> builder)
    {
        builder.ToTable("SERVICE_PROVIDER_CERTIFICATES", "GT");

        builder.ConfigureAuditableEntity<ServiceProviderCertificate, long>();

        builder.Property(x => x.FileName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.ContentType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.FileSize)
            .IsRequired();

        builder.Property(x => x.Content)
            .IsRequired();

        builder.HasOne(x => x.Profile)
            .WithMany(x => x.Certificates)
            .HasForeignKey(x => x.ServiceProviderProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.SourceRequestAttachmentId)
            .IsRequired();

        // هر مدرک درخواست فقط یک‌بار به پروفایل منتقل شود.
        builder.HasIndex(x => x.SourceRequestAttachmentId)
            .IsUnique();
    }
}