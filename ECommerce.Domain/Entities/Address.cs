using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ECommerce.Domain.Entities
{
    public class Address
    {
        [Required, MaxLength(250)]
        public string Street { get; private set; } = null!;
        [Required, MaxLength(100)]
        public string City { get; private set; } = null!;
        [Required, MaxLength(100)]
        public string State { get; private set; } = null!;
        [Required, MaxLength(20)]
        public string SessionalCode { get; private set; } = null!;
        [Required, MaxLength(100)]
        public string Country { get; private set; } = null!;
        private Address() { }
        public Address(string street, string city, string state, string sessionalCode, string country)
        {
            Street = street;
            City = city;
            State = state;
            SessionalCode = sessionalCode;
            Country = country;
        }
    }
}