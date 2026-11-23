using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonBooking.Contracts.Service.Dtos
{
    public class UpdateServiceRequest
    {
        [Required] public long Id { get; set; }
        [Required] public int CategoryId { get; set; }
        [Required] public string Title { get; set; } = null!;
        [Required] public string Code { get; set; } = null!;
        public string? Description { get; set; }
        [Required] public decimal BasePrice { get; set; }
        [Required] public TimeSpan BaseDuration { get; set; }
        public string? Glyph { get; set; }
        public List<long> MediaIdsToKeep { get; set; } = new();
        public List<CreateServiceMediaRequest> Media { get; set; } = new();
    }
}
