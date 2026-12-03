namespace BeautySalonBooking.Contracts.Request.Dtos;

public class RequestTypeResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsPaymentRequired { get; set; }
}
