using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonBooking.Contracts.Service.Dtos
{
    public class CreateServiceRequest
    {
        [Required] public int CategoryId { get; set; }
        [Required] public string Title { get; set; } = null!;
        [Required] public string Code { get; set; } = null!;
        public string? Description { get; set; }
        [Required] public decimal BasePrice { get; set; }
        [Required] public TimeSpan BaseDuration { get; set; }
        public string? Glyph { get; set; }
        public List<CreateServiceMediaRequest> Media { get; set; } = new();
    }
    public class CreateServiceMediaRequest
    {
        public string FileName { get; set; } = null!;
        public string ContentType { get; set; } = null!;
        public string Base64Content { get; set; } = null!;
        public int DisplayOrder { get; set; }
    }
}
