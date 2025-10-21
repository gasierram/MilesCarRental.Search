using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObjects
{
    public class Location
    {
        public string City { get; init; } // e.g., Bogotá
        public string Country { get; init; }
        private Location() { }

        public Location(string city, string country)
        {
            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("City cannot be empty");
            if (string.IsNullOrWhiteSpace(country))
                throw new ArgumentException("Country cannot be empty");
            City = city;
            Country = country;
        }
        public override bool Equals(object? obj)
        {
            if(obj is not Location other)
                return false;
            return City.Equals(other.City, StringComparison.OrdinalIgnoreCase)
                        && Country.Equals(other.Country, StringComparison.OrdinalIgnoreCase);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(City.ToLowerInvariant(), Country.ToLowerInvariant());
        }
    }
}
