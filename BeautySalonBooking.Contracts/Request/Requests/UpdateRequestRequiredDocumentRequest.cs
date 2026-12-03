using System.ComponentModel.DataAnnotations;

namespace BeautySalonBooking.Contracts.Request.Requests;

public class UpdateRequestRequiredDocumentRequest
{
    public int Id { get; set; }
    public bool IsRequired { get; set; }
    public int DisplayOrder { get; set; }
}
