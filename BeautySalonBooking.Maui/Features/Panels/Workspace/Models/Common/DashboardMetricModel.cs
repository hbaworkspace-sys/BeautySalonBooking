namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Common;

public sealed class DashboardMetricModel
{
    public string Title { get; init; } = string.Empty;

    public string Value { get; init; } = string.Empty;

    public string? Detail { get; init; }

    public string? Glyph { get; init; }
}