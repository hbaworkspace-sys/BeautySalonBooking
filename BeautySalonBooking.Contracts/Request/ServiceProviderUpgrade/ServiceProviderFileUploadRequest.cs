
using System.ComponentModel.DataAnnotations;

namespace BeautySalonBooking.Contracts.Request.ServiceProviderUpgrade;

public class ServiceProviderFileUploadRequest
{
    public string FileName { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public string Base64Content { get; set; } = null!;
}
