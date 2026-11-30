using BeautySalonBooking.Contracts.Common;
using BeautySalonBooking.Contracts.Request.Dtos;
using BeautySalonBooking.Maui.Common.Services;
using BeautySalonBooking.Maui.Features.Request.Constants;
using Microsoft.Extensions.Logging;

namespace BeautySalonBooking.Maui.Features.Request.Services;

public sealed class RequestApiService
: BaseApiService,
  IRequestApiService
{
    public RequestApiService(
        HttpClient httpClient,
        ILogger<RequestApiService> logger)
        : base(httpClient, logger)
    {
    }

    public Task<ApiResponse_New<List<RequestRequiredDocumentDto>>>
        GetByRequestTypeAsync(
            int requestTypeId,
            CancellationToken cancellationToken = default)
    {
        var url =
            $"{RequestRoutes.GetByRequestType}/{requestTypeId}";

        return GetAsync<List<RequestRequiredDocumentDto>>(
            url,
            cancellationToken);
    }
}