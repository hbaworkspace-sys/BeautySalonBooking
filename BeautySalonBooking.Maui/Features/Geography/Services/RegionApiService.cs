using BeautySalonBooking.Contracts.Common;
using BeautySalonBooking.Contracts.Geography.Dtos;
using BeautySalonBooking.Maui.Common.Services;
using BeautySalonBooking.Maui.Features.Geography.Constants;
using Microsoft.Extensions.Logging;

namespace BeautySalonBooking.Maui.Features.Geography.Services;

public sealed class RegionApiService : BaseApiService, IRegionApiService
{
    public RegionApiService(
        HttpClient httpClient,
        ILogger<RegionApiService> logger)
        : base(httpClient, logger)
    {
    }

    public Task<ApiResponse_New<List<RegionDto>>> GetByParentIdAsync(
        int? parentId = null,
        CancellationToken cancellationToken = default)
        => GetAsync<List<RegionDto>>(
            parentId.HasValue
                ? $"{RegionRoutes.GetByParentId}?parentId={parentId.Value}"
                : RegionRoutes.GetByParentId,
            cancellationToken);
}