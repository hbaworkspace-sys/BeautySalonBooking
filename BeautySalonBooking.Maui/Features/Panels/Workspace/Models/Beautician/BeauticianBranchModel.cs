namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Beautician;

public sealed class BeauticianBranchModel
{
    public long BranchId { get; init; }
    public long BranchMemberId { get; init; }
    public string BranchTitle { get; init; } = string.Empty;
    public string? BranchRoleTitle { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
    public bool HasEndDate => EndDate.HasValue;
    public IReadOnlyList<string> ServiceTitles { get; init; }
        = Array.Empty<string>();

    public string ServicesDisplay =>
        ServiceTitles.Count == 0
            ? "خدمتی ثبت نشده"
            : string.Join("، ", ServiceTitles);
}
