using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    public struct DeliveryAddress
    {
        public string Street;
        public string City;
        public int buildingNumber;
        public DeliveryAddress(int BuildingNumber, string street, string city)
        {
            buildingNumber = BuildingNumber;
            Street = street;
            City = city;
        }
        public void GetfullAddress()
        {
            Console.WriteLine($" {buildingNumber} ,{Street}, {City}");
        }
    }
}
