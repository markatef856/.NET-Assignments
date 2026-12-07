using System;
using System.Collections.Generic;
using System.Text;
using OOP_Session02;

namespace OOP_Session02
{
    public class ExpressShipment : Shipment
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
                return (double)(base.EstimatedCost +( double)ExtraFee);
            }
        }
        public override void PrintShipment()
        {
            Console.WriteLine("----------Express Shipment----------");
            base.PrintShipment();
            Console.WriteLine($"ExtraFee: {ExtraFee}");
        }
    }
}
