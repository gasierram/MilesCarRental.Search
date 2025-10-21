using Domain.Entities;
using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Specifications
{
    public class AvailableVehiclesSpecification : Specification<InventoryItem>
    {
        private readonly Market _market;
        private readonly Location _pickupLoc;
        private readonly Location _dropoffLoc;
        public AvailableVehiclesSpecification(Market market, Location pickupLoc, Location dropoffLoc)
        {
            _market = market;
            _pickupLoc = pickupLoc;
            _dropoffLoc = dropoffLoc;
        }
        
        public override Expression<Func<InventoryItem, bool>> ToExpression()
        {
            return item =>  item.Vehicle.BelongsToMarket(_market) &&
            item.PickupLocation.Equals(_pickupLoc);
        }
    }
}
