using BeautySalonBooking.Domain.RequestAggregate.Entities;
using BeautySalonBooking.Domain.RequestAggregate.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonBooking.Infrastructure.Persistence.Repositories
{
    public class RequestRepository : Repository<Request, long>, IRequestRepository
    {
        public RequestRepository(BeautyDbContext context) : base(context) { }


        public async Task<List<ServiceProviderBranchRequest>> GetByBranchIdWithDetailsAsync(
       long branchId,
       CancellationToken ct = default)
        {
            return await _context.ServiceProviderBranchRequests
                .AsNoTracking()
                .Include(x => x.Request)
                    .ThenInclude(r => r.User)
                        .ThenInclude(u => u.Person)
                .Include(x => x.Request)
                    .ThenInclude(r => r.ServiceProviderRequestDetail)
                .Include(x => x.Services)
                    .ThenInclude(s => s.BranchService)
                        .ThenInclude(bs => bs.Service)
                .Where(x => x.BranchId == branchId && x.IsActive)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task<ServiceProviderBranchRequest?> GetWithDetailsAsync(long id, CancellationToken ct = default)
        {
            return await _context.ServiceProviderBranchRequests
                .Include(x => x.Request)
                    .ThenInclude(r => r.User)
                        .ThenInclude(u => u.Person)
                .Include(x => x.Services)
                    .ThenInclude(s => s.BranchService)
                .FirstOrDefaultAsync(x => x.Id == id && x.IsActive, ct);
        }
    }


}
