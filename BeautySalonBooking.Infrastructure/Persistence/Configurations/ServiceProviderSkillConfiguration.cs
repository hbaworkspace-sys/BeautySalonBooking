using BeautySalonBooking.Domain.ServiceProviderAggregate.Entities;
using BeautySalonBooking.Infrastructure.Persistence.Configurations.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeautySalonBooking.Infrastructure.Persistence.Configurations;

public sealed class ServiceProviderSkillConfiguration
    : IEntityTypeConfiguration<ServiceProviderSkill>
{
    public void Configure(EntityTypeBuilder<ServiceProviderSkill> builder)
    {
        builder.ToTable("SERVICE_PROVIDER_SKILLS", "GT");

        builder.ConfigureAuditableEntity<ServiceProviderSkill, long>();

        builder.HasOne(x => x.Profile)
            .WithMany(x => x.Skills)
            .HasForeignKey(x => x.ServiceProviderProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Category)
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.SourceRequestSkillId)
            .IsRequired();

        // یک تخصص در پروفایل نباید دوبار ثبت شود.
        builder.HasIndex(x => new
        {
            x.ServiceProviderProfileId,
            x.CategoryId
        }).IsUnique();

        // یک مهارت تأییدشده از درخواست فقط یک‌بار منتقل شود.
        builder.HasIndex(x => x.SourceRequestSkillId)
            .IsUnique();
    }
}