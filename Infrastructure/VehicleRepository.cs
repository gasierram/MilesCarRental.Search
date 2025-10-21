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
    public class VehicleRepository : EntityRepository<Vehicle> , IVehicleRepository
    {

        public VehicleRepository(AppDbContext dbContext) : base(dbContext) { }

        public async Task<IEnumerable<InventoryItem>> SearchAvailableAsync(Location pickup, Location dropoff, DateRange dateRange, Market market)
        {
            return await _dbContext.InventoryItems
                .Include(i => i.Vehicle)
                .Include(i => i.Market)
                .Where(i =>
                    i.PickupLocation.Equals(pickup) &&
                    i.DropOffLocation.Equals(dropoff) &&
                    i.AvaliabilityPeriod.Equals(dateRange))
                .ToListAsync();
        }

        //specification pattern
        public async Task<IEnumerable<Vehicle>> GetAllAsync(AvailableVehiclesSpecification spec)
        {
            return (IEnumerable<Vehicle>)await _dbContext.InventoryItems
                .Include(i => i.Vehicle)
                .Where(Vehicle => spec.Equals(Vehicle.Vehicle)).ToListAsync();
        }

        public async Task<IEnumerable<Vehicle>> GetVehiclesAsync()
        {
            return await _dbContext.InventoryItems.Select(ValueTask => ValueTask.Vehicle).ToListAsync();
        }

    }
}
