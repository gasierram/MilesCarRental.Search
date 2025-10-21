using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Vehicle
    {
        public Guid Id { get; init; }
        public string Brand { get; private set; }        // e.g., Toyota
        public string PlateNumber { get; private set; }       // e.g., PGK600
        public string Model { get; private set; }       // e.g., Corolla
        public string Category { get; private set; }    // e.g., Economy, SUV
        public Market Market { get; private set; }  // market assigment, e.g., "BOG"

        public Vehicle(string brand, string plateNumber, string model, string category, Market market)
        {
            Id = Guid.NewGuid();
            Brand = brand;
            PlateNumber = plateNumber;
            Model = model;
            Category = category;
            Market = market;
        }
        private Vehicle() { }

        public bool BelongsToMarket(Market market) => Market.Id == market.Id;

    }
}
