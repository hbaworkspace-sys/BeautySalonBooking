
using BeautySalonBooking.Contracts.Organization.Responses;
using BeautySalonBooking.Contracts.Branch.Branch.Responses;
using BeautySalonBooking.Maui.Common.Services;
using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;
using Microsoft.Extensions.Logging;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Services;

public sealed class WorkLocationApiService : BaseApiService, IWorkLocationService
{
    private IReadOnlyList<OrganizationItemModel>? _organizations;
    private IReadOnlyList<BranchItemModel>? _branches;

    private readonly SemaphoreSlim _organizationsLock = new(1, 1);
    private readonly SemaphoreSlim _branchesLock = new(1, 1);

    public WorkLocationApiService(
        HttpClient httpClient,
        ILogger<WorkLocationApiService> logger)
        : base(httpClient, logger)
    {
    }

    public async Task<PagedResult<OrganizationItemModel>> SearchOrganizationsAsync(
        string searchText,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        await EnsureOrganizationsLoadedAsync(cancellationToken);

        searchText = searchText?.Trim() ?? string.Empty;
        page = Math.Max(page, 1);
        pageSize = Math.Max(pageSize, 1);

        var filtered = _organizations!
            .Where(x =>
                x.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                (x.Description?.Contains(
                    searchText,
                    StringComparison.OrdinalIgnoreCase) ?? false))
            .ToList();

        var items = filtered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResult<OrganizationItemModel>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            HasMore = page * pageSize < filtered.Count
        };
    }

    public async Task<IReadOnlyList<BranchItemModel>> GetBranchesAsync(
        long organizationId,
        CancellationToken cancellationToken = default)
    {
        await EnsureBranchesLoadedAsync(cancellationToken);

        return _branches!
            .Where(x => x.OrganizationId == organizationId)
            .Select(x => new BranchItemModel
            {
                Id = x.Id,
                OrganizationId = x.OrganizationId,
                Title = x.Title,
                Address = x.Address
            })
            .ToList();
    }

    private async Task EnsureOrganizationsLoadedAsync(
        CancellationToken cancellationToken)
    {
        if (_organizations is not null)
            return;

        await _organizationsLock.WaitAsync(cancellationToken);

        try
        {
            if (_organizations is not null)
                return;

            var response = await GetAsync<GetOrganizationsResponse>(
                "api/Organization/all",
                cancellationToken);

            if (!response.IsSuccess || response.Payload is null)
                throw new InvalidOperationException(
                    response.Message ?? "دریافت سازمان‌ها ناموفق بود.");

            _organizations = response.Payload.Organizations
                .Select(x => new OrganizationItemModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    Description = x.Slogan,
                    Logo = x.Media
                        .OrderBy(m => m.DisplayOrder)
                        .Select(m => m.Content is { Length: > 0 }
                            ? $"data:{m.ContentType};base64,{Convert.ToBase64String(m.Content)}"
                            : null)
                        .FirstOrDefault(x => x is not null)
                })
                .ToList();
        }
        finally
        {
            _organizationsLock.Release();
        }
    }

    private async Task EnsureBranchesLoadedAsync(
        CancellationToken cancellationToken)
    {
        if (_branches is not null)
            return;

        await _branchesLock.WaitAsync(cancellationToken);

        try
        {
            if (_branches is not null)
                return;

            var response = await GetAsync<GetBranchesResponse>(
                "api/Branch/all",
                cancellationToken);

            if (!response.IsSuccess || response.Payload is null)
                throw new InvalidOperationException(
                    response.Message ?? "دریافت شعب ناموفق بود.");

            _branches = response.Payload.Branches
                .Select(x => new BranchItemModel
                {
                    Id = x.Id,
                    OrganizationId = x.OrganizationId,
                    Title = x.Title
                })
                .ToList();
        }
        finally
        {
            _branchesLock.Release();
        }
    }
}
