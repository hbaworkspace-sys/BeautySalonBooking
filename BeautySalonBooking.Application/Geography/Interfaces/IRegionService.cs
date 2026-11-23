using BeautySalonBooking.Contracts.Common;
using BeautySalonBooking.Contracts.Geography.Dtos;
using BeautySalonBooking.Contracts.Geography.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonBooking.Application.Geography.Interfaces
{
    public interface IRegionService
    {
        Task<ApiResponse_New<int>> CreateAsync(CreateRegionRequest request, CancellationToken ct = default);
        Task<ApiResponse_New<bool>> UpdateAsync(UpdateRegionRequest request, CancellationToken ct = default);
        Task<ApiResponse_New<bool>> DeleteAsync(int id, CancellationToken ct = default);
        Task<ApiResponse_New<List<RegionDto>>> GetByParentIdAsync(int? parentId, CancellationToken ct = default);
    }
}
