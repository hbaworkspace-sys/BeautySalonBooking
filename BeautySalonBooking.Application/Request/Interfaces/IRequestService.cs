using BeautySalonBooking.Contracts.Common;
using BeautySalonBooking.Contracts.Request.Dtos;
using BeautySalonBooking.Contracts.Request.OrganizationUpgrade;
using BeautySalonBooking.Contracts.Request.Requests;
using BeautySalonBooking.Contracts.Request.ServiceProviderUpgrade;
using BeautySalonBooking.Domain.RequestAggregate.Entities;

namespace BeautySalonBooking.Application.Request.Interfaces;

public interface IRequestService
{
    Task ChangeStatusAsync(ChangeRequestStatusDto dto, CancellationToken ct = default);
    Task<List<RequestListDto>> GetAllAsync(CancellationToken ct = default);
    Task<RequestSubmissionResponseDto> CreateOrganizationUpgradeRequestAsync(CreateOrganizationUpgradeRequest dto, CancellationToken ct = default);
    Task ApproveOrganizationUpgradeRequestAsync(ApproveOrganizationUpgradeRequest dto, CancellationToken ct = default);
    Task ApproveServiceProviderRequestAsync(ApproveOrganizationUpgradeRequest dto, CancellationToken ct = default);
    Task<OrganizationUpgradeStatusDto> GetOrganizationUpgradeStatusAsync(CancellationToken ct = default);
    Task<RequestSubmissionResponseDto> CreateServiceProviderUpgradeRequestAsync(CreateServiceProviderUpgradeRequest dto, CancellationToken ct = default);
    Task<ServiceProviderUpgradeStatusDto> GetServiceProviderUpgradeStatusAsync(CancellationToken ct = default);


    Task<ApiResponse_New<List<ServiceProviderBranchRequestListDto>>> GetByBranchIdAsync(
        long branchId,
        CancellationToken ct = default);

    Task<ApiResponse_New<bool>> ApproveServiceProviderBranchAsync(ApproveServiceProviderBranchRequestDto dto, CancellationToken ct = default);
}