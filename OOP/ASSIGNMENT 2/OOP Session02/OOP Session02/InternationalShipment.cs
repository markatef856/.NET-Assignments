using System;
using System.Collections.Generic;
using System.Text;
using OOP_Session02;

namespace OOP_Session02
{
    public class InternationalShipment : Shipment
    {
        public InternationalShipment(string destinationCountry,decimal customsFee ,string trackingCode, string description, int weight, double deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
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
        public override int EstimatedCost
        {
            get
            {
                return (int)(base.EstimatedCost + CustomsFee);
            }
        }
    }
}
