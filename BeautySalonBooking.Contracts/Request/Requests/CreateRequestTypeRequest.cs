namespace BeautySalonBooking.Contracts.Request.Requests;

public class CreateRequestTypeRequest
{
    public string Title { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsPaymentRequired { get; set; }
}
