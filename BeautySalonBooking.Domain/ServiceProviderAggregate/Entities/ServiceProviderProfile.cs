
using BeautySalonBooking.Domain.Base.Entities;
using BeautySalonBooking.Domain.Identity.UserAggregate.Entities;

namespace BeautySalonBooking.Domain.ServiceProviderAggregate.Entities;

public class ServiceProviderProfile : AuditableEntity<long>
{
    public long UserId { get; private set; }
    public User User { get; private set; } = null!;

    public long SourceRequestId { get; private set; }

    public string DisplayName { get; private set; } = null!;
    public string? Biography { get; private set; }
    public int? ExperienceYears { get; private set; }
    public string? Instagram { get; private set; }
    public string? Website { get; private set; }
    public string? AdditionalInfo { get; private set; }

    private readonly List<ServiceProviderSkill> _skills = new();
    public IReadOnlyCollection<ServiceProviderSkill> Skills => _skills;

    private readonly List<ServiceProviderCertificate> _certificates = new();
    public IReadOnlyCollection<ServiceProviderCertificate> Certificates => _certificates;

    private ServiceProviderProfile()
    {
    }

    public ServiceProviderProfile(
        long userId,
        long sourceRequestId,
        string displayName,
        string? biography,
        int? experienceYears,
        string? instagram,
        string? website,
        string? additionalInfo)
    {
        if (userId <= 0)
            throw new ArgumentOutOfRangeException(nameof(userId));

        if (sourceRequestId <= 0)
            throw new ArgumentOutOfRangeException(nameof(sourceRequestId));

        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);

        UserId = userId;
        SourceRequestId = sourceRequestId;
        DisplayName = displayName.Trim();
        Biography = biography;
        ExperienceYears = experienceYears;
        Instagram = instagram;
        Website = website;
        AdditionalInfo = additionalInfo;
    }

    public void AddSkill(ServiceProviderSkill skill)
    {
        ArgumentNullException.ThrowIfNull(skill);

        if (_skills.Any(x => x.CategoryId == skill.CategoryId))
            return;

        _skills.Add(skill);
    }

    public void AddCertificate(ServiceProviderCertificate certificate)
    {
        ArgumentNullException.ThrowIfNull(certificate);

        _certificates.Add(certificate);
    }

    public void Update(
        string displayName,
        string? biography,
        int? experienceYears,
        string? instagram,
        string? website,
        string? additionalInfo)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);

        DisplayName = displayName.Trim();
        Biography = biography;
        ExperienceYears = experienceYears;
        Instagram = instagram;
        Website = website;
        AdditionalInfo = additionalInfo;
    }
}
