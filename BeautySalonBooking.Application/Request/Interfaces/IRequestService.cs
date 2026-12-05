using BeautySalonBooking.Contracts.Request.Dtos;
using BeautySalonBooking.Contracts.Request.OrganizationUpgrade;
using BeautySalonBooking.Contracts.Request.Requests;

namespace BeautySalonBooking.Application.Request.Interfaces;

public interface IRequestService
{
    Task<long> CreateFullRequestAsync(CreateFullRequest dto, CancellationToken ct = default);
    Task ChangeStatusAsync(ChangeRequestStatusDto dto, CancellationToken ct = default);
    Task<List<RequestListDto>> GetAllAsync(CancellationToken ct = default);
    Task<RequestSubmissionResponseDto> CreateOrganizationUpgradeRequestAsync(CreateOrganizationUpgradeRequest dto, CancellationToken ct = default);
    Task ApproveOrganizationUpgradeRequestAsync(ApproveOrganizationUpgradeRequest dto, CancellationToken ct = default);
    Task<OrganizationUpgradeStatusDto> GetOrganizationUpgradeStatusAsync(CancellationToken ct = default);
}