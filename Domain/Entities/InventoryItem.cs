using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class InventoryItem
    {
        public Guid Id { get; init; }
        public Vehicle Vehicle { get; private set; }

        public Location PickupLocation { get; private set; }
        public Location DropOffLocation { get; private set; }
        public Market Market { get; private set; }
        public DateRange AvaliabilityPeriod { get; private set; }

        private InventoryItem() { }

        public InventoryItem(Vehicle vehicle, DateRange dateRange, Location pickupLocation, Location dropOffLocation, Market market)
        {
            if (vehicle == null) throw new ArgumentNullException(nameof(vehicle));
            if (market == null) throw new ArgumentNullException(nameof(market));

            Id = Guid.NewGuid();
            Vehicle = vehicle;
            AvaliabilityPeriod = dateRange;
            PickupLocation = pickupLocation;
            DropOffLocation = dropOffLocation;
        }

        public bool IsAvailableForPeriod(DateRange requestedPeriod)
        {
            return AvaliabilityPeriod.Contains(requestedPeriod.Start);
        }

        public bool IsAvailable(Location pickup, Location dropoff, DateRange range)
        {
            return PickupLocation.Equals(pickup)
                && DropOffLocation.Equals(dropoff)
                && AvaliabilityPeriod.Equals(range);
        }
    }
}
