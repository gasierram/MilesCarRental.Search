using Domain.ValueObjects;

namespace Domain.Entities
{
    public class Market
    {
        public int Id { get; init; }
        public string Name { get; private set; }    // e.g., Bogotá
        private readonly List<Location> _locations = new();
        public IReadOnlyCollection<Location> Locations => _locations;

        private Market() { }
        public Market(int id, string name)
        {
            Id = id;
            Name = name;    
        }

        public void AddLocation(Location location)
        {
            if(_locations.Any(location => location.Equals(location)))
            {
                throw new InvalidOperationException("Location already exists in the market.");
            }
            _locations.Add(location);
        }
    }
}