using System.ComponentModel.DataAnnotations;

namespace BeautySalonBooking.Contracts.Request.OrganizationUpgrade;

public class OrganizationUpgradeLocationRequest
{
    public int CountryId { get; set; }

    public int ProvinceId { get; set; }

    public int CountyId { get; set; }

    public int? DistrictId { get; set; }

    public int? RuralDistrictId { get; set; }

    public int? VillageId { get; set; }

    public string FullAddress { get; set; } = null!;

    public string? PostalCode { get; set; }

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }
}