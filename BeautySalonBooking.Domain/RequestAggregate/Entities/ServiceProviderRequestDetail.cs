
using BeautySalonBooking.Domain.Base.Entities;

namespace BeautySalonBooking.Domain.RequestAggregate.Entities;

public class ServiceProviderRequestDetail : AuditableEntity<long>
{
    public long RequestId { get; private set; }

    public Request Request { get; private set; } = null!;

    public string DisplayName { get; private set; } = null!;

    public string? Biography { get; private set; }

    public int? ExperienceYears { get; private set; }

    public string? Instagram { get; private set; }

    public string? Website { get; private set; }

    public string? AdditionalInfo { get; private set; }

    private readonly List<ServiceProviderRequestSkill> _skills = new();

    public IReadOnlyCollection<ServiceProviderRequestSkill> Skills => _skills;

    public void AddSkill(ServiceProviderRequestSkill skill)
    {
        ArgumentNullException.ThrowIfNull(skill);

        if (_skills.Any(x => x.CategoryId == skill.CategoryId))
            return;

        _skills.Add(skill);
    }

    private ServiceProviderRequestDetail()
    {
    }

    public ServiceProviderRequestDetail(
        string displayName,
        string? biography,
        int? experienceYears,
        string? instagram,
        string? website,
        string? additionalInfo)
    {
        DisplayName = displayName;
        Biography = biography;
        ExperienceYears = experienceYears;
        Instagram = instagram;
        Website = website;
        AdditionalInfo = additionalInfo;
    }

    public void Update(
        string displayName,
        string? biography,
        int? experienceYears,
        string? instagram,
        string? website,
        string? additionalInfo)
    {
        DisplayName = displayName;
        Biography = biography;
        ExperienceYears = experienceYears;
        Instagram = instagram;
        Website = website;
        AdditionalInfo = additionalInfo;
    }
    public void SetRequest(Request request)
    {
        ArgumentNullException.ThrowIfNull(request);

        Request = request;

        if (request.Id > 0)
            RequestId = request.Id;
    }
}
