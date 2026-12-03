namespace BeautySalonBooking.Contracts.Request.Dtos;

public class RequestSubmissionResponseDto
{
    public long RequestId { get; set; }

    public string TrackingCode { get; set; } = null!;

    public DateTime SubmittedAt { get; set; }

    public string Status { get; set; } = null!;
}