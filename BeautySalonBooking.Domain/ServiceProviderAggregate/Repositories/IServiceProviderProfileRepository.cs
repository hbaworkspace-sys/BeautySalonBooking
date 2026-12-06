using BeautySalonBooking.Domain.Base.Repositories;
using BeautySalonBooking.Domain.ServiceAggregate.Entities;
using BeautySalonBooking.Domain.ServiceProviderAggregate.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonBooking.Domain.ServiceProviderAggregate.Repositories
{
    public interface IServiceProviderProfileRepository : IRepository<ServiceProviderProfile, long>
    {

    }
}
