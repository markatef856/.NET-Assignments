using System;
using System.Collections.Generic;
using System.Text;
using OOP_Session02;

namespace OOP_Session02
{
    public class ExpressShipment : Shipment
    {
        public ExpressShipment(decimal extraFee, string trackingCode, string description, int weight, double deliveryFee,DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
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
        public override int EstimatedCost
        {
            get
            {
                return (int)(base.EstimatedCost + ExtraFee);
            }
        }
    }
}
