using BeautySalonBooking.Contracts.Request.Dtos;
using BeautySalonBooking.Contracts.Request.Requests;

namespace BeautySalonBooking.Application.Request.Interfaces;

public interface IRequestRequiredDocumentService
{
    Task<int> CreateAsync(CreateRequestRequiredDocumentRequest dto, CancellationToken ct = default);
    Task UpdateAsync(UpdateRequestRequiredDocumentRequest dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<List<RequestRequiredDocumentDto>> GetByRequestTypeIdAsync(int requestTypeId, CancellationToken ct = default);
}
