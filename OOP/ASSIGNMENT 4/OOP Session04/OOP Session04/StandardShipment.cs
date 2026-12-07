using System;
using System.Collections.Generic;
using System.Text;
using OOP_Session02;

namespace OOP_Session02
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, double weight, double deliveryFee): base(trackingCode, description, weight, deliveryFee)
        {
            
        }
        public override void PrintShipment()
        {
            Console.WriteLine("----------Standard Shipment----------"); 
            base.PrintShipment();
        }
    }
}
