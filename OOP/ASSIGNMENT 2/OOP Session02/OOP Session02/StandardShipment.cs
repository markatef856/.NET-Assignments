using System;
using System.Collections.Generic;
using System.Text;
using OOP_Session02;

namespace OOP_Session02
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, int weight, double deliveryFee,DeliveryAddress destination): base(trackingCode, description, weight, deliveryFee, destination)
        {
            
        }
    }
}
