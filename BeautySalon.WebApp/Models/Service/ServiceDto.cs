namespace BeautySalonBooking.WebApp.Models.Service
{
    public class ServiceDto
    {
        public long Id { get; set; }
        public int CategoryId { get; set; }
        public string CategoryTitle { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal BasePrice { get; set; }
        public TimeSpan BaseDuration { get; set; }
        public string? Glyph { get; set; }
        public List<ServiceMediaDto> Media { get; set; } = new();
    }

    public class ServiceMediaDto
    {
        public long Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public byte[] Content { get; set; } = Array.Empty<byte>();
        public int DisplayOrder { get; set; }
    }

}
