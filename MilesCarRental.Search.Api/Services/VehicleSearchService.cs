using AutoMapper;
using Azure.Core;
using Domain.DTOs;
using Domain.Entities;
using Domain.Specifications;
using Domain.ValueObjects;
using Infrastructure;

namespace MilesCarRental.Search.Api.Services
{
    public class VehicleSearchService : IVehicleSearchService
    {
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IRepository<Market> _marketRepository;
        private readonly IRepository<Customer> _customerRepository;

        public VehicleSearchService(IVehicleRepository vehicleRepository, IRepository<Market> marketRepository, IRepository<Customer> customerRepository)
        {
            _marketRepository = marketRepository;
            _vehicleRepository = vehicleRepository;
            _customerRepository = customerRepository;
        }

        public async Task<IEnumerable<InventoryItem>> SearchAsync(VehicleSearchRequestDto req)
        {
            var market = await _marketRepository.GetByIdAsync(req.ClientLocationCode);
            if (market == null)
            {
                _marketRepository.AddAsync(new Market(req.ClientLocationCode, req.ClientLocationName)).Wait();
            }
            var pickup = new Location(req.PickupLocation.City, req.PickupLocation.Country);
            var dropoff = new Location(req.ReturnLocation.City, req.ReturnLocation.Country);



            var spec = new AvailableVehiclesSpecification(market, pickup, dropoff);
            return await _vehicleRepository.SearchAvailableAsync(pickup, dropoff, new DateRange(req.PickupDate, req.ReturnDate), market);
        }

        public async Task<IEnumerable<Vehicle>> GetAllAsync()
        {
            return await _vehicleRepository.ListAsync();
        }

        public async Task<IEnumerable<Vehicle>> GetAvailableVehiclesAsync(VehicleSearchRequestDto req)
        {
            var pickup = new Location(req.PickupLocation.City, req.PickupLocation.Country);
            var dropoff = new Location(req.ReturnLocation.City, req.ReturnLocation.Country);

            var market = await _marketRepository.GetByIdAsync(req.ClientLocationCode);
            var spec = new AvailableVehiclesSpecification(market, pickup, dropoff);

            return await _vehicleRepository.GetAllAsync(spec);
        }

        public async Task<Market> CreateMarketAsync(int id, string name)
        {
            var existing = await _marketRepository.GetByIdAsync(id);
            if (existing != null)
                throw new InvalidOperationException("Market already exists.");

            var market = new Market(id, name);

            await _marketRepository.AddAsync(market);
            
            return market;
        }
    }

}
