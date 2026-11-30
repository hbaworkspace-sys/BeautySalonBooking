
using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Services;

public interface IWorkLocationService
{
    Task<PagedResult<OrganizationItemModel>> SearchOrganizationsAsync(
        string searchText,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BranchItemModel>> GetBranchesAsync(
        long organizationId,
        CancellationToken cancellationToken = default);
}
