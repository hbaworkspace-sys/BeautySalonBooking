namespace BeautySalonBooking.Contracts.Service.Dtos;

public class ServiceMediaDto
{
    public long Id { get; set; }
    public string FileName { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public long FileSize { get; set; }
    public byte[] Content { get; set; } = null!;
    public int DisplayOrder { get; set; }
}