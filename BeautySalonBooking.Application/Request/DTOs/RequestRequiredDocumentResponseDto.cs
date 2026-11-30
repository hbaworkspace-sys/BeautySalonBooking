using BeautySalonBooking.Contracts.Common.Enums;

namespace BeautySalonBooking.Application.Request.DTOs;

public class RequestRequiredDocumentResponseDto
{
    public int Id { get; set; }
    public int RequestTypeId { get; set; }
    public string RequestTypeTitle { get; set; } = null!;
    public int DocumentTypeId { get; set; }
    public string DocumentTypeTitle { get; set; } = null!;
    public bool IsRequired { get; set; }
    public int DisplayOrder { get; set; }
    public RequestDocumentSection Section { get; set; }
}
