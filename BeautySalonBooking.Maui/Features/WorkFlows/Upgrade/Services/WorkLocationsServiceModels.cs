
namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Services;

public sealed class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = [];
    public int Page { get; init; }
    public int PageSize { get; init; }
    public bool HasMore { get; init; }
}

public sealed class OrganizationSearchItem
{
    public long Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? Address { get; init; }
    public string? Logo { get; init; }
}

public sealed class BranchSearchItem
{
    public long Id { get; init; }
    public long OrganizationId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Address { get; init; }
    public bool IsSelected { get; init; }
    public IReadOnlyList<int> ExpertiseIds { get; init; } = [];
}
