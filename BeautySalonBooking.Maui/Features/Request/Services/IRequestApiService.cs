using BeautySalonBooking.Contracts.Common;
using BeautySalonBooking.Contracts.Request.Dtos;

namespace BeautySalonBooking.Maui.Features.Request.Services;
public interface IRequestApiService
{
    Task<ApiResponse_New<List<RequestRequiredDocumentDto>>>
        GetByRequestTypeAsync(
            int requestTypeId,
            CancellationToken cancellationToken = default);
}