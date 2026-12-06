using System.ComponentModel.DataAnnotations;

namespace BeautySalonBooking.Contracts.Request.ServiceProviderUpgrade;

public class ServiceProviderBranchSelectionRequest
{
    public long BranchId { get; set; }

    public List<long> BranchServiceIds { get; set; } = [];
}
