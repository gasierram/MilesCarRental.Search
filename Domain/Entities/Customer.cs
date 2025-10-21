using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Customer
    {
        public Guid Id { get; private set; }
        public string FullName { get; private set; }
        public string Email { get; private set; }
        public Location Location { get; private set; }

        private Customer() { }

        public Customer(string fullName, string email, Location location)
        {
            Id = Guid.NewGuid();
            FullName = fullName;
            Email = email;
            Location = location;
        }
    }
}
