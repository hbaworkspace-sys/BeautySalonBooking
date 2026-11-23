using BeautySalonBooking.Domain.Base.Entities;
using BeautySalonBooking.Domain.BranchAggregate.Entities;
using BeautySalonBooking.Domain.CategoryAggregate.Entities;

namespace BeautySalonBooking.Domain.ServiceAggregate.Entities;

public class Service : AuditableSoftDeleteEntity<long>
{
    public int CategoryId { get; private set; }
    public Category Category { get; private set; } = null!;

    public string Title { get; private set; } = null!;
    public string Code { get; private set; } = null!;
    public string? Description { get; private set; }
    public decimal BasePrice { get; private set; }
    public TimeSpan BaseDuration { get; private set; }

    public string? Glyph { get; private set; }
    private readonly List<BranchService> _branchServices = new();
    public IReadOnlyCollection<BranchService> BranchServices => _branchServices;

    public ICollection<ServiceMedia> Media { get; private set; } = new List<ServiceMedia>();

    private Service() { }

    public Service(
        int categoryId,
        string title,
        string code,
        decimal basePrice,
        TimeSpan baseDuration,
        string? description = null,
        string? glyph = null)
    {
        CategoryId = categoryId;
        Title = title;
        Code = code;
        BasePrice = basePrice;
        BaseDuration = baseDuration;
        Description = description;
        Glyph = glyph;
    }

    public void Update(
        int categoryId,
        string title,
        string code,
        decimal basePrice,
        TimeSpan baseDuration,
        string? description,
        string? glyph)
    {
        CategoryId = categoryId;
        Title = title;
        Code = code;
        BasePrice = basePrice;
        BaseDuration = baseDuration;
        Description = description;
        Glyph = glyph;
    }

    public void AddMedia(ServiceMedia media) => Media.Add(media);
    public void RemoveMedia(ServiceMedia media) => Media.Remove(media);
}