using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session04
{
    struct DeliveryAddress
    {
        private string city;
        private string street;
        private int buildingNumber;

        public string City
        {
            get { return city; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    city = value;
            }
        }
        public string Street
        {
            get { return street; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    street = value;
            }
        }
        public int BuildingNumber
        {
            get { return buildingNumber; }
            set
            {
                if(value > 0)
                    buildingNumber = value;
            }
        }
        public DeliveryAddress()
        {
            City = "Unknown";
            Street = "Unknown";
            BuildingNumber = 1;
        }
        public DeliveryAddress(string city, string street , int buildingNumber )
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
        public string GetfullAddress()
        {
            return $"{BuildingNumber} {Street} street, {City}";
        }
    }
}
