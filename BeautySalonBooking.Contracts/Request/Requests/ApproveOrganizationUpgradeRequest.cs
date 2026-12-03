using System.ComponentModel.DataAnnotations;

namespace BeautySalonBooking.Contracts.Request.Requests;

public class ApproveOrganizationUpgradeRequest
{
    public long RequestId { get; set; }
    public string? ReviewDescription { get; set; }
}
