using BeautySalonBooking.Contracts.Common;
using BeautySalonBooking.Contracts.Request.Dtos;
using BeautySalonBooking.Contracts.Request.OrganizationUpgrade;
using BeautySalonBooking.Contracts.Request.ServiceProviderUpgrade;

namespace BeautySalonBooking.Maui.Features.Request.Services;

public interface IRequestApiService
{
    Task<ApiResponse_New<List<RequestRequiredDocumentDto>>>
        GetByRequestTypeAsync(
            int requestTypeId,
            CancellationToken cancellationToken = default);

    Task<ApiResponse_New<RequestSubmissionResponseDto>>
    CreateOrganizationUpgradeAsync(
        CreateOrganizationUpgradeRequest request,
        CancellationToken cancellationToken = default);

    Task<ApiResponse_New<OrganizationUpgradeStatusDto>>
    GetOrganizationUpgradeStatusAsync(
        CancellationToken cancellationToken = default);

    Task<ApiResponse_New<RequestSubmissionResponseDto>>
    CreateServiceProviderUpgradeAsync(
        CreateServiceProviderUpgradeRequest request,
        CancellationToken cancellationToken = default);


    Task<ApiResponse_New<ServiceProviderUpgradeStatusDto>>
    GetServiceProviderUpgradeStatusAsync(
        CancellationToken cancellationToken = default);
}