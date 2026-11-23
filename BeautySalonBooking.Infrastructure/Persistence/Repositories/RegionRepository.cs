using BeautySalonBooking.Domain.GeographyAggregate.Entities;
using BeautySalonBooking.Domain.GeographyAggregate.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonBooking.Infrastructure.Persistence.Repositories
{
    public class RegionRepository : Repository<Region, int>, IRegionRepository
    {
        public RegionRepository(BeautyDbContext context) : base(context) { }

        public async Task<List<Region>> GetChildrenAsync(int? parentId, CancellationToken ct = default)
        {
            return await _context.Regions
                .AsNoTracking()
                .Where(x => x.ParentId == parentId && !x.IsDeleted)
                .OrderBy(x => x.Name)
                .ToListAsync(ct);
        }

        public async Task<bool> CodeExistsAsync(string code, int? excludeId = null, CancellationToken ct = default)
        {
            var query = _context.Regions.Where(x => x.Code == code && !x.IsDeleted);
            if (excludeId.HasValue)
                query = query.Where(x => x.Id != excludeId.Value);
            return await query.AnyAsync(ct);
        }
    }
}
