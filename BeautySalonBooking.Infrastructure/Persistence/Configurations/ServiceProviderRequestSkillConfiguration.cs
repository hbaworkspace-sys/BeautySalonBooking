
using BeautySalonBooking.Domain.RequestAggregate.Entities;
using BeautySalonBooking.Infrastructure.Persistence.Configurations.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeautySalonBooking.Infrastructure.Persistence.Configurations;

public sealed class ServiceProviderRequestSkillConfiguration
    : IEntityTypeConfiguration<ServiceProviderRequestSkill>
{
    public void Configure(
        EntityTypeBuilder<ServiceProviderRequestSkill> builder)
    {
        builder.ToTable("SERVICE_PROVIDER_REQUEST_SKILLS", "REQ");

        builder.ConfigureAuditableEntity<ServiceProviderRequestSkill, long>();

        builder.HasOne(x => x.RequestDetail)
            .WithMany(x => x.Skills)
            .HasForeignKey(x => x.ServiceProviderRequestDetailId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Category)
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.ServiceProviderRequestDetailId,
            x.CategoryId
        }).IsUnique();
    }
}
