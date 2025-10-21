using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTOs
{
    public class VehicleSearchRequestDto
    {
        public LocationDto PickupLocation{ get; set; }   // mandatory
        public LocationDto ReturnLocation { get; set; }   // opt, si null -> same as pickup
        public int ClientLocationCode { get; set; }   // market of the client
        public DateTime PickupDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public string ClientLocationName { get; set; }
    }
}
