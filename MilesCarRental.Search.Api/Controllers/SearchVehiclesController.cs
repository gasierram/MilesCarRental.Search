using Domain.DTOs;
using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.AspNetCore.Mvc;
using MilesCarRental.Search.Api.Services;
using System.Threading.Tasks;

namespace MilesCarRental.Search.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SearchVehiclesController : ControllerBase
    {
        private readonly IVehicleSearchService _vehicleSearchService;
        public SearchVehiclesController(IVehicleSearchService vehicleSearchService)
        {
            _vehicleSearchService = vehicleSearchService;
        }
        [HttpGet("search")]
        public async Task<IActionResult> SearchVehicles([FromQuery] VehicleSearchRequestDto request)
        {
            var pickup = new Location(request.PickupLocation.City, request.PickupLocation.Country);

            var results = await _vehicleSearchService.SearchAsync(request);
            return Ok(results);
        }

        [HttpGet("vehicles")]
        public async Task<IActionResult> GetAll()
        {
            var results = await _vehicleSearchService.GetAllAsync();
            return Ok(results);
        }
    }
}
