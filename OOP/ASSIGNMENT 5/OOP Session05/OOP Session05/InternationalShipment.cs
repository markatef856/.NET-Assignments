using System;
using System.Collections.Generic;
using System.Text;
using OOP_Session05;

namespace OOP_Session05
{
    public class InternationalShipment : Shipment , ITrackable, IInsurable
    {
        public InternationalShipment()
        {
            
        }
        public InternationalShipment(string destinationCountry,decimal customsFee ,string trackingCode, string description, double weight, double deliveryFee) : base(trackingCode, description, weight, deliveryFee)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        private string _DestinationCountry;
        private decimal _CustomsFee;
        public string DestinationCountry 
        {
            get
            {
                return _DestinationCountry;
            }
            set
            {
                if(string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("DestinationCountry cannot be null, empty, or whitespace.");
                }
                else
                {
                    _DestinationCountry = value;
                }
            }
        }
        public decimal CustomsFee 
        {
            get
            {
                return _CustomsFee;
            }
            set
            {
                if(value < 0)
                {
                    Console.WriteLine("CustomsFee cannot be negative.");
                }
                else
                {
                    _CustomsFee = value;
                }
            }
        }
        public override double EstimatedCost
        {
            get
            {
                return (double)DeliveryFee + (Weight * 5) + (double)CustomsFee;
            }
        }
        public override void PrintShipment()
        {
            Console.WriteLine("----------International Shipment----------");
            
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"DestinationCountry: {DestinationCountry}");
            Console.WriteLine($"CustomsFee: {CustomsFee}");
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report for {TrackingCode}: Destination = {DestinationCountry}, Customs Fee = {CustomsFee}");
        }

        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        public override string CalculateInsurance()
        {
            return "International Shipment Insurance :" + (decimal)(EstimatedCost * 0.12);
        }
        public override Shipment CopyShipment()
        {
            InternationalShipment copy = new InternationalShipment(DestinationCountry, CustomsFee, TrackingCode, Description, Weight, DeliveryFee);
            copy.Destination = this.Destination;
            return copy;
        }
        public override Shipment DeepCopy()
        {
            return new InternationalShipment(DestinationCountry, CustomsFee, TrackingCode, Description, Weight, DeliveryFee)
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
