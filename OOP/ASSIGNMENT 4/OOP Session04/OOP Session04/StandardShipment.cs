using System;
using System.Collections.Generic;
using System.Text;
using OOP_Session04;

namespace OOP_Session04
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
    }
}
