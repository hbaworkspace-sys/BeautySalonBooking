using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonBooking.Contracts.Request.Dtos
{
    public class ApproveServiceProviderBranchRequestDto
    {
        [Required] public long BranchRequestId { get; set; }
        public string? ReviewDescription { get; set; }
    }
}
