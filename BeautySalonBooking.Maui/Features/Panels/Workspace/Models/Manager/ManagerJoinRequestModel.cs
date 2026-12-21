namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Manager;

public sealed class ManagerJoinRequestModel
{
    public long RequestId { get; init; }

    public string TrackingCode { get; init; } = string.Empty;

    public string PersonFullName { get; init; } = string.Empty;

    public string? DisplayName { get; init; }

    public string Status { get; init; } = string.Empty;

    public DateTime SubmittedAt { get; init; }

    public IReadOnlyList<string> SelectedServiceTitles { get; init; }
        = Array.Empty<string>();
}