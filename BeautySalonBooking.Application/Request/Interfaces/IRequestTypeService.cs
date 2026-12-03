using BeautySalonBooking.Contracts.Request.Dtos;
using BeautySalonBooking.Contracts.Request.Requests;

namespace BeautySalonBooking.Application.Request.Interfaces;

public interface IRequestTypeService
{
    Task<int> CreateAsync(CreateRequestTypeRequest dto, CancellationToken ct = default);
    Task<List<RequestTypeResponseDto>> GetAllAsync(CancellationToken ct = default);
}
