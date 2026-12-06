
using BeautySalonBooking.Domain.Base.Entities;
using BeautySalonBooking.Domain.CategoryAggregate.Entities;

namespace BeautySalonBooking.Domain.ServiceProviderAggregate.Entities;

public class ServiceProviderSkill : AuditableEntity<long>
{
    public long ServiceProviderProfileId { get; private set; }

    public ServiceProviderProfile Profile { get; private set; } = null!;

    public int CategoryId { get; private set; }

    public Category Category { get; private set; } = null!;

    public long SourceRequestSkillId { get; private set; }

    private ServiceProviderSkill()
    {
    }

    public ServiceProviderSkill(
        int categoryId,
        long sourceRequestSkillId)
    {
        if (categoryId <= 0)
            throw new ArgumentOutOfRangeException(nameof(categoryId));

        if (sourceRequestSkillId <= 0)
            throw new ArgumentOutOfRangeException(nameof(sourceRequestSkillId));

        CategoryId = categoryId;
        SourceRequestSkillId = sourceRequestSkillId;
    }
}
