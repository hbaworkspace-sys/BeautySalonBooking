using System.ComponentModel.DataAnnotations;

namespace BeautySalonBooking.Contracts.Request.Requests;

public class UpdateDocumentTypeRequest
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string? Description { get; set; }
}
