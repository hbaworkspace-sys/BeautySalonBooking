using BeautySalonBooking.Domain.Base.Repositories;
using BeautySalonBooking.Domain.RequestAggregate.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonBooking.Domain.RequestAggregate.Repositories
{
    public interface IRequestRepository : IRepository<Request, long>
    {
        Task<List<ServiceProviderBranchRequest>> GetByBranchIdWithDetailsAsync(
      long branchId,
      CancellationToken ct = default);

        Task<ServiceProviderBranchRequest?> GetWithDetailsAsync(long id, CancellationToken ct = default);
    }
}
