using System;
using System.Collections.Generic;
using System.Text;
using OOP_Session02;

namespace OOP_Session02
{
    public class InternationalShipment : Shipment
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
                return base.EstimatedCost + (double)CustomsFee;
            }
        }
        public override void PrintShipment()
        {
            Console.WriteLine("----------International Shipment----------");
            base.PrintShipment();
            Console.WriteLine($"DestinationCountry: {DestinationCountry}");
            Console.WriteLine($"CustomsFee: {CustomsFee}");
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report for {TrackingCode}: Destination = {DestinationCountry}, Customs Fee = {CustomsFee}");
        }
    }
}
