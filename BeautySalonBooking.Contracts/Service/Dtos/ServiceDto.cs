namespace BeautySalonBooking.Contracts.Service.Dtos;

public class ServiceDto
{
    public long Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryTitle { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string? Description { get; set; }
    public decimal BasePrice { get; set; }
    public TimeSpan BaseDuration { get; set; }
    public string? Glyph { get; set; }
    public List<ServiceMediaDto> Media { get; set; } = new();
}
