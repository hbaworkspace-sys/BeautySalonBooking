using BeautySalonBooking.Domain.Base.Repositories;
using BeautySalonBooking.Domain.ServiceAggregate.Entities;

namespace BeautySalonBooking.Domain.ServiceAggregate.Repositories;

public interface IServiceRepository : IRepository<Service, long>
{
    Task<IReadOnlyList<Service>> GetByCategoryIdAsync(
        int categoryId,
        CancellationToken cancellationToken = default);

    Task<Service?> GetWithMediaAsync(long id, CancellationToken ct = default);
    Task<Service?> GetByCodeAsync(string code, CancellationToken ct = default);
    Task<bool> CodeExistsAsync(string code, long? excludeId = null, CancellationToken ct = default);

}