using BeautySalonBooking.Contracts.Service.Dtos;

namespace BeautySalonBooking.WebApp.Models.Service
{
    public class UpdateServiceRequest
    {
        public long Id { get; set; }
        public int CategoryId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal BasePrice { get; set; }
        public TimeSpan BaseDuration { get; set; }
        public string? Glyph { get; set; }
        public List<long> MediaIdsToKeep { get; set; } = new();
        public List<CreateServiceMediaRequest> Media { get; set; } = new();
    }

}
