using System;
using System.Collections.Generic;
using System.Text;
using OOP_Session05;

namespace OOP_Session05
{
    public class ExpressShipment : Shipment , ITrackable, IInsurable
    {
        public ExpressShipment(decimal extraFee, string trackingCode, string description, double weight, double deliveryFee) : base(trackingCode, description, weight, deliveryFee)
        {
            ExtraFee = extraFee;
        }
        private decimal _ExtraFee;
        public decimal ExtraFee
        {
            get
            {
                return _ExtraFee;
            }

            set
            {
                if (value < 0)
                {
                    Console.WriteLine("ExtraFee cannot be negative.");
                }
                else
                {
                    _ExtraFee = value;
                }
            }
         }
        public override double EstimatedCost
        {
            get
            {
                return (double)DeliveryFee + (Weight * 5)+ (double)ExtraFee;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("----------Express Shipment----------");
            
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"ExtraFee: {ExtraFee}");
        }

        public override  string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }

        public override string CalculateInsurance()
        {
            return "Express Shipment Insurance :" + (decimal)(EstimatedCost * 0.08);
        }
        public override Shipment CopyShipment()
        {
            ExpressShipment copy = new ExpressShipment(ExtraFee, TrackingCode, Description, Weight, DeliveryFee);
            copy.Destination = this.Destination;
            return copy;
        }
        public override Shipment DeepCopy()
        {
            return new ExpressShipment(ExtraFee, TrackingCode, Description, Weight, DeliveryFee)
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
