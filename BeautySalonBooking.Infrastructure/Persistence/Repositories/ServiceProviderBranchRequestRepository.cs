using BeautySalonBooking.Domain.RequestAggregate.Entities;
using BeautySalonBooking.Domain.RequestAggregate.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonBooking.Infrastructure.Persistence.Repositories
{
    public class ServiceProviderBranchRequestRepository : Repository<ServiceProviderBranchRequest, long>, IServiceProviderBranchRequestRepository
    {
        public ServiceProviderBranchRequestRepository(BeautyDbContext context) : base(context) { }


    }
}
