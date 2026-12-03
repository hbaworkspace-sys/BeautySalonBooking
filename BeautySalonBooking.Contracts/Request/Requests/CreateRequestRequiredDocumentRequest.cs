using System.ComponentModel.DataAnnotations;

namespace BeautySalonBooking.Contracts.Request.Requests;

public class CreateRequestRequiredDocumentRequest
{
    public int RequestTypeId { get; set; }
    public int DocumentTypeId { get; set; }
    public bool IsRequired { get; set; }
    public int DisplayOrder { get; set; }
    public int Section { get; set; }
}
