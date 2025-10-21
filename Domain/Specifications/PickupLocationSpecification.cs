using Domain.Entities;
using Domain.Specifications;
using Domain.ValueObjects;
using System.Linq.Expressions;

namespace MilesCarRental.Search.Api.Services
{
    public class PickupLocationSpecification : Specification<Location>
    {
        private readonly Location _pickupLocation;

        public PickupLocationSpecification(Location pickupLocation)
        {
            _pickupLocation = pickupLocation;
        }

        public override Expression<Func<Location, bool>> ToExpression()
        {
            return item => item.City.Equals(_pickupLocation);
        }
    }

}