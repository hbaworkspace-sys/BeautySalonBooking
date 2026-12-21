
namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Beautician;

public class BeauticianJoinRequestModel
{
    public long RequestId { get; set; }

    public string TrackingCode { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime SubmittedAt { get; set; }

    public IReadOnlyList<string> SelectedServiceTitles { get; set; }
        = [];

    public string ServicesDisplay =>
        SelectedServiceTitles.Count == 0
            ? "خدمتی انتخاب نشده است"
            : string.Join("، ", SelectedServiceTitles);

    public string StatusTitle => Status switch
    {
        "Pending" => "در انتظار بررسی",
        "Approved" => "تأیید شده",
        "Rejected" => "رد شده",
        "Cancelled" => "لغو شده",
        _ => "نامشخص"
    };

    public string StatusColor => Status switch
    {
        "Pending" => "#A16D31",
        "Approved" => "#397353",
        "Rejected" => "#A75454",
        "Cancelled" => "#777777",
        _ => "#777777"
    };
}
