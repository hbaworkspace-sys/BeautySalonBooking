using BeautySalonBooking.Domain.Base.Entities;
using BeautySalonBooking.Domain.GeographyAggregate.Enums;

namespace BeautySalonBooking.Domain.GeographyAggregate.Entities;

public class Region : AuditableSoftDeleteEntity<int>
{
    public int? ParentId { get; private set; }
    public Region? Parent { get; private set; }

    public string Name { get; private set; } = null!;
    public string Code { get; private set; } = null!;
    public RegionType Type { get; private set; }


    private readonly List<Region> _children = new();
    public IReadOnlyCollection<Region> Children => _children;

    // 👇 سازنده خالی برای EF Core
    private Region() { }

    // 👇 سازنده برای استفاده در کد (ریشه)
    public Region(string name, string code, RegionType type)
    {
        Name = name;
        Code = code;
        Type = type;
    }

    // 👇 سازنده برای استفاده در کد (فرزند)
    public Region(string name, string code, RegionType type, int parentId)
    {
        Name = name;
        Code = code;
        Type = type;
        ParentId = parentId;
    }

    // 👇 متد برای به‌روزرسانی
    public void Update(string name, string code, RegionType type)
    {
        Name = name;
        Code = code;
        Type = type;
    }

}