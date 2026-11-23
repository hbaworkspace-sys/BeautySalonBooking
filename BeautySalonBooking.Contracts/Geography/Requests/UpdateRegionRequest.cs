using BeautySalonBooking.Contracts.Geography.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonBooking.Contracts.Geography.Requests
{
    public class UpdateRegionRequest
    {
        [Required] public int Id { get; set; }
        [Required] public string Name { get; set; } = null!;
        [Required] public string Code { get; set; } = null!;
        [Required] public RegionType Type { get; set; }
    }
}
