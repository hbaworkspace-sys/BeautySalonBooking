using BeautySalonBooking.Contracts.Geography.Enums;

namespace BeautySalonBooking.Contracts.Geography.Dtos;

public class RegionDto
{
    public int Id { get; init; }
    public int? ParentId { get; init; }
    public string Name { get; init; } = null!;
    public string Code { get; init; } = null!;
    public RegionType Type { get; init; }
}