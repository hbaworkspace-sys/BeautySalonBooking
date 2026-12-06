using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonBooking.Contracts.Request.Dtos
{
    public class ServiceProviderBranchRequestListDto
    {
        public long RequestId { get; set; }
        public string TrackingCode { get; set; } = null!;
        public string PersonFullName { get; set; } = null!;
        public string? DisplayName { get; set; } // اگر در ServiceProviderRequestDetail وجود دارد
        public string Status { get; set; } = null!;
        public DateTime SubmittedAt { get; set; }
        public List<SelectedBranchServiceDto> SelectedServices { get; set; } = new();
    }

    public class SelectedBranchServiceDto
    {
        public long BranchServiceId { get; set; }
        public long ServiceProviderBranchRequestId { get; set; }
        public string ServiceTitle { get; set; } = null!;
        public decimal Price { get; set; }
        public TimeSpan Duration { get; set; }
    }
}
