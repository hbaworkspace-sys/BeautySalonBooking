using BeautySalonBooking.Domain.Base.Entities;
using BeautySalonBooking.Domain.GeographyAggregate.Entities;
using BeautySalonBooking.Domain.GeographyAggregate.Enums;
using BeautySalonBooking.Domain.OrganizationAggregate.Enums;

namespace BeautySalonBooking.Domain.RequestAggregate.Entities;

public class OrganizationRequestDetail : AuditableEntity<long>
{
    public long RequestId { get; private set; }
    public Request Request { get; private set; } = null!;

    public string? OrganizationName { get; private set; }
    public string? OrganizationDescription { get; private set; }
    public string? PhoneNumber { get; private set; }
    public string? MobileNumber { get; private set; }
    public string? Website { get; private set; }
    public string? Instagram { get; private set; }
    public string? Email { get; private set; }
    public string? Whatsapp { get; private set; }
    public string? BranchName { get; private set; }
    public string? BranchDescription { get; private set; }

    public OrganizationType OrganizationType { get; private set; }

    public int CountryId { get; private set; }
    public int ProvinceId { get; private set; }
    public int CountyId { get; private set; }
    public int? DistrictId { get; private set; }
    public int? RuralDistrictId { get; private set; }
    public int? VillageId { get; private set; }

    public int RegionId { get; private set; }
    public Region Region { get; private set; }

    public RegionLevel RegionLevel { get; private set; }

    public string? Address { get; private set; }
    public string? PostalCode { get; private set; }
    public string? LicenseNumber { get; private set; }
    public DateTime? LicenseIssuedDate { get; private set; }
    public DateTime? LicenseExpireDate { get; private set; }
    public string? Slogan { get; private set; }
    public string? AdditionalInfo { get; private set; }

    private OrganizationRequestDetail() { }

    public OrganizationRequestDetail(
        string? organizationName,
        string? organizationDescription,
        string? phoneNumber,
        string? mobileNumber,
        string? website,
        string? instagram,
        string? email,
        string? whatsapp,
        string? branchName,
        string? branchDescription,
        int regionId,
        string? address,
        string? postalCode,
        string? licenseNumber,
        DateTime? licenseIssuedDate,
        DateTime? licenseExpireDate,
        string? slogan,
        string? additionalInfo,
        OrganizationType organizationType,
        int countryId,
        int provinceId,
        int countyId,
        int? districtId,
        int? ruralDistrictId,
        int? villageId,
        RegionLevel regionLevel)
    {
        OrganizationName = organizationName;
        OrganizationDescription = organizationDescription;
        PhoneNumber = phoneNumber;
        MobileNumber = mobileNumber;
        Website = website;
        Instagram = instagram;
        Email = email;
        Whatsapp = whatsapp;
        BranchName = branchName;
        BranchDescription = branchDescription;
        Address = address;
        PostalCode = postalCode;
        LicenseNumber = licenseNumber;
        LicenseIssuedDate = licenseIssuedDate;
        LicenseExpireDate = licenseExpireDate;
        Slogan = slogan;
        AdditionalInfo = additionalInfo;
        OrganizationType = organizationType;
        CountryId = countryId;
        ProvinceId = provinceId;
        CountyId = countyId;
        DistrictId = districtId;
        RuralDistrictId = ruralDistrictId;
        VillageId = villageId;
        RegionId = regionId;
        RegionLevel = regionLevel;
    }
}