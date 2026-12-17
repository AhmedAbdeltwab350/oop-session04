using System;
using System.Collections.Generic;
using System.Text;

namespace oop04Assignment
{
    internal class DeliveryAddress
    {
        public string Street { get; private set; }
        public string City { get; private set; }
        public string Country { get; private set; }

        public DeliveryAddress(string street, string city, string country)
        {
            if (string.IsNullOrWhiteSpace(street))
                throw new ArgumentException("Street cannot be empty.");

            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("City cannot be empty.");

            if (string.IsNullOrWhiteSpace(country))
                throw new ArgumentException("Country cannot be empty.");

            Street = street;
            City = city;
            Country = country;
        }
    }
}
