using BeautySalonBooking.Domain.Base.Repositories;
using BeautySalonBooking.Domain.GeographyAggregate.Entities;

namespace BeautySalonBooking.Domain.GeographyAggregate.Repositories;

public interface IRegionRepository : IRepository<Region, int>
{
    // 👇 دریافت فرزندان بر اساس ParentId
    Task<List<Region>> GetChildrenAsync(int? parentId, CancellationToken ct = default);

    // 👇 بررسی تکراری نبودن کد
    Task<bool> CodeExistsAsync(string code, int? excludeId = null, CancellationToken ct = default);
}
//public interface IRegionRepository
//{
//    Task<List<Region>> GetRootRegionsAsync();

//    Task<List<Region>> GetChildRegionsAsync(int parentId);
//}