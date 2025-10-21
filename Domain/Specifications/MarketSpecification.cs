using Domain.Entities;
using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Specifications
{
    public class MarketSpecification : Specification<Market>
    {
        private List<Location> _locations { get; set; }
        public MarketSpecification(List<Location> locations) 
        {
            _locations = locations;
        }
        public override System.Linq.Expressions.Expression<Func<Market, bool>> ToExpression()
        {
            return market => _locations.All(v => _locations.Contains(v));
        }
    }
}
