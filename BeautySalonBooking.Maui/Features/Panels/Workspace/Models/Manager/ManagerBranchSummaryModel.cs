namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Manager;

public sealed class ManagerBranchSummaryModel
{
    public long BranchId { get; init; }

    public string Title { get; init; } = string.Empty;

    public string? Description { get; init; }

    public string? Glyph { get; init; }

    public int StaffCount { get; init; }

    public int TodayAppointmentCount { get; init; }
}