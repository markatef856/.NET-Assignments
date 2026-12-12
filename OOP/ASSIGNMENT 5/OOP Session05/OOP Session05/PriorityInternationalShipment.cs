using System;
using System.Collections.Generic;
using System.Text;
using OOP_Session05;
namespace OOP_Session05
{
    public class PriorityInternationalShipment : InternationalShipment
    {

        public sealed override void GenerateCustomsReport()
        {
            base.GenerateCustomsReport();
        }
        public PriorityInternationalShipment() { }

        public PriorityInternationalShipment(string destinationCountry, decimal customsFee, string trackingCode, string description, double weight, double deliveryFee)
            : base(destinationCountry, customsFee, trackingCode, description, weight, deliveryFee)
        {
        }

        public override Shipment CopyShipment()
        {
            PriorityInternationalShipment copy = new PriorityInternationalShipment(DestinationCountry, CustomsFee, TrackingCode, Description, Weight, DeliveryFee);
            copy.Destination = this.Destination;
            return copy;
        }
    }
}
