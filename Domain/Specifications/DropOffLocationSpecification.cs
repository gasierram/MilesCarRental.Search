using Domain.Entities;
using Domain.Specifications;
using Domain.ValueObjects;
using System.Linq.Expressions;

namespace MilesCarRental.Search.Api.Services
{
    public class DropoffLocationSpecification : Specification<Location>
    {
        private readonly Location _dropoffLocation;

        public DropoffLocationSpecification(Location dropoffLocation)
        {
            _dropoffLocation = dropoffLocation;
        }

        public override Expression<Func<Location, bool>> ToExpression()
        {
            return item => item.City.Equals(_dropoffLocation);
        }
    }

}