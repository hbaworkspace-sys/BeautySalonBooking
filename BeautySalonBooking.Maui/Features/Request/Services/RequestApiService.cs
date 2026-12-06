using BeautySalonBooking.Contracts.Common;
using BeautySalonBooking.Contracts.Request.Dtos;
using BeautySalonBooking.Contracts.Request.OrganizationUpgrade;
using BeautySalonBooking.Contracts.Request.ServiceProviderUpgrade;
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

    public Task<ApiResponse_New<RequestSubmissionResponseDto>>
        CreateOrganizationUpgradeAsync(
            CreateOrganizationUpgradeRequest request,
            CancellationToken cancellationToken = default)
    {
        return PostAsync<CreateOrganizationUpgradeRequest, RequestSubmissionResponseDto>(
            RequestRoutes.CreateOrganizationUpgrade,
            request,
            cancellationToken);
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

    public Task<ApiResponse_New<OrganizationUpgradeStatusDto>>
    GetOrganizationUpgradeStatusAsync(
        CancellationToken cancellationToken = default)
    {
        return GetAsync<OrganizationUpgradeStatusDto>(
            RequestRoutes.GetOrganizationUpgradeStatus,
            cancellationToken);
    }

    public Task<ApiResponse_New<RequestSubmissionResponseDto>>
    CreateServiceProviderUpgradeAsync(
        CreateServiceProviderUpgradeRequest request,
        CancellationToken cancellationToken = default)
    {
        return PostAsync<CreateServiceProviderUpgradeRequest, RequestSubmissionResponseDto>(
            RequestRoutes.CreateServiceProviderUpgrade,
            request,
            cancellationToken);
    }

    public Task<ApiResponse_New<ServiceProviderUpgradeStatusDto>>
    GetServiceProviderUpgradeStatusAsync(
        CancellationToken cancellationToken = default)
    {
        return GetAsync<ServiceProviderUpgradeStatusDto>(
            RequestRoutes.GetServiceProviderUpgradeStatus,
            cancellationToken);
    }
}