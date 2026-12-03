using System.ComponentModel.DataAnnotations;

namespace BeautySalonBooking.Contracts.Request.OrganizationUpgrade;

public class OrganizationLogoUploadRequest
{
    public string FileName { get; set; } = null!;

    public string ContentType { get; set; } = null!;

    public string Base64Content { get; set; } = null!;
}