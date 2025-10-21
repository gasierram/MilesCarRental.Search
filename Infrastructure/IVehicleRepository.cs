using Domain.Entities;
using Domain.Specifications;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public interface IVehicleRepository : IRepository<Vehicle>
    {
        Task<IEnumerable<InventoryItem>> SearchAvailableAsync(Location pickup, Location dropoff, DateRange dateRange, Market market);

        Task<IEnumerable<Vehicle>> GetAllAsync(AvailableVehiclesSpecification spec);
        Task<IEnumerable<Vehicle>> GetVehiclesAsync();

    }
}
