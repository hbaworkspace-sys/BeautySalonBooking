using BeautySalonBooking.Contracts.Common.Enums;

namespace BeautySalonBooking.Contracts.Request.Dtos;

public class RequestRequiredDocumentDto
{
    public int Id { get; init; }

    public int RequestTypeId { get; init; }

    public string RequestTypeTitle { get; init; } = string.Empty;

    public int DocumentTypeId { get; init; }

    public string DocumentTypeTitle { get; init; } = string.Empty;

    public bool IsRequired { get; init; }

    public int DisplayOrder { get; init; }

    public RequestDocumentSection Section { get; init; }
}