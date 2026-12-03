using BeautySalonBooking.Contracts.Request.Dtos;
using BeautySalonBooking.Contracts.Request.Requests;

namespace BeautySalonBooking.Application.Request.Interfaces;

public interface IDocumentTypeService
{
    Task<int> CreateAsync(CreateDocumentTypeRequest dto, CancellationToken ct = default);
    Task UpdateAsync(UpdateDocumentTypeRequest dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<List<DocumentTypeResponseDto>> GetAllAsync(CancellationToken ct = default);
}
