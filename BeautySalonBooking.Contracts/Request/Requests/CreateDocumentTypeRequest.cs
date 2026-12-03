using System.ComponentModel.DataAnnotations;

namespace BeautySalonBooking.Contracts.Request.Requests;
public class CreateDocumentTypeRequest
{
    public string Title { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string? Description { get; set; }
}
