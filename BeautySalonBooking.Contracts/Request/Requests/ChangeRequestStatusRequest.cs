using BeautySalonBooking.Contracts.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace BeautySalonBooking.Contracts.Request.Requests;

public class ChangeRequestStatusDto
{
    public long RequestId { get; set; }

    public RequestStatus NewStatus { get; set; }

    public RequestHistoryAction Action { get; set; } // مثلا Approved, Rejected
    public string? Description { get; set; }
}
