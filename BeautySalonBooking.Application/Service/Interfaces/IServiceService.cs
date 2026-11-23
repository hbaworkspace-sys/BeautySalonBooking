using BeautySalonBooking.Contracts.Common;
using BeautySalonBooking.Contracts.Service.Dtos;
using BeautySalonBooking.Contracts.Service.Requests;
using BeautySalonBooking.Contracts.Service.Responses;

namespace BeautySalonBooking.Application.Service.Interfaces;

public interface IServiceService
{
    /// <summary>
    /// دریافت لیست خدمات بر اساس شناسه دسته‌بندی.
    /// </summary>
    Task<ApiResponse_New<GetServicesByCategoryResponse>> GetByCategoryAsync(
        GetServicesByCategoryRequest request,
        CancellationToken cancellationToken);

    Task<ApiResponse_New<long>> CreateAsync(CreateServiceRequest request, CancellationToken ct = default);
    Task<ApiResponse_New<bool>> UpdateAsync(UpdateServiceRequest request, CancellationToken ct = default);
    Task<ApiResponse_New<bool>> DeleteAsync(long id, CancellationToken ct = default);
    Task<ApiResponse_New<ServiceDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<ApiResponse_New<List<ServiceDto>>> GetAllAsync(CancellationToken ct = default);
}