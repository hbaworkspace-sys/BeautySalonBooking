using BeautySalonBooking.Contracts.Authentication.Enums;

namespace BeautySalonBooking.Contracts.Request.OrganizationUpgrade;

public class OrganizationUpgradePersonalInformationRequest
{
    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string FatherName { get; set; } = null!;

    public string? BirthDate { get; set; }

    public string NationalCode { get; set; } = null!;

    public string BirthCertificateSerial { get; set; } = null!;

    public string BirthCertificateNumber { get; set; } = null!;

    public string? Email { get; set; }

    public string MobileNumber { get; set; } = null!;

    public Gender Gender { get; set; } = Gender.Female;

    public int? BirthRegionId { get; set; }
}