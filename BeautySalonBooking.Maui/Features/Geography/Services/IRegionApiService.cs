using BeautySalonBooking.Contracts.Common;
using BeautySalonBooking.Contracts.Geography.Dtos;

namespace BeautySalonBooking.Maui.Features.Geography.Services;

public interface IRegionApiService
{
    Task<ApiResponse_New<List<RegionDto>>> GetByParentIdAsync(
        int? parentId = null,
        CancellationToken cancellationToken = default);
}