using BeautySalonBooking.Domain.ServiceAggregate.Entities;
using BeautySalonBooking.Domain.ServiceAggregate.Repositories;
using BeautySalonBooking.Domain.ServiceProviderAggregate.Entities;
using BeautySalonBooking.Domain.ServiceProviderAggregate.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonBooking.Infrastructure.Persistence.Repositories
{
    public class ServiceProviderProfileRepository : Repository<ServiceProviderProfile, long>, IServiceProviderProfileRepository
    {
        private readonly BeautyDbContext _context;

        public ServiceProviderProfileRepository(BeautyDbContext context)
            : base(context)
        {
            _context = context;
        }
    }
}
