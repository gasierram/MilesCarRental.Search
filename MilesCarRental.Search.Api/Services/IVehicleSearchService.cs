using Domain.DTOs;
using Domain.Entities;

namespace MilesCarRental.Search.Api.Services
{
    public interface IVehicleSearchService
    {
        Task<IEnumerable<InventoryItem>> SearchAsync(VehicleSearchRequestDto request);
        Task<IEnumerable<Vehicle>> GetAllAsync();

    }
}
