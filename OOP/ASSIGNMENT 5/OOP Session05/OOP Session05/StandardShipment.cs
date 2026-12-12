using System;
using System.Collections.Generic;
using System.Text;
using OOP_Session05;

namespace OOP_Session05
{
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode, string description, double weight, double deliveryFee): base(trackingCode, description, weight, deliveryFee)
        {
            
        }
        public override double EstimatedCost
        {
            get
            {
                return (double)DeliveryFee + (Weight * 5);
            }
        }

        public override string CalculateInsurance()
        {
            return "Standard Shipment Insurance :" + (decimal)(EstimatedCost * 0.05);
        }

        public override string GetTrackingStatus()
        {
        
            return $"Shipment {TrackingCode} is Ready.";
        }

        public override void PrintShipment()
        {
            Console.WriteLine("----------Standard Shipment----------");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }
        public override Shipment CopyShipment()
        {
            StandardShipment copy = new StandardShipment(TrackingCode, Description, Weight, DeliveryFee);
            copy.Destination = this.Destination;
            return copy;
        }
        public override Shipment DeepCopy()
        {
            return new StandardShipment(TrackingCode, Description, Weight, DeliveryFee)
            {
                Destination =new DeliveryAddress
                {
                    buildingNumber = Destination.buildingNumber,
                    Street = Destination.Street,
                    City = Destination.City
                }
            };
        }
    }
}
