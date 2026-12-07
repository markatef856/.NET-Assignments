using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    public class Shipment
    {
        #region PrivateFields
        private string _TrackingCode;
        private string _Description;
        private int _Weight;
        private double _DeliveryFee;

        private DeliveryAddress _Destination;
        #endregion

        #region PublicProperties
        public string TrackingCode
        {
            get
            {
                return _TrackingCode;
            }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("TrackingCode cannot be null, empty, or whitespace.");
                }
                else
                {
                    _TrackingCode = value;
                }

            }
        }
        public string Description
        {
            get
            {
                return _Description;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Description cannot be null, empty, or whitespace.");
                }
                else
                {
                    _Description = value;
                }

            }
        }
        public int Weight
        {
            get
            {
                return _Weight;
            }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Weight must be greater than 0");
                }
                else
                {
                    _Weight = value;
                }
            }
        }
        public double DeliveryFee
        {
            get
            {
                return _DeliveryFee;
            }
            private set
            {
                if (value < 0)
                {
                    Console.WriteLine("DeliveryFee must be greater than 0");
                }
                else
                {
                    _DeliveryFee = value;
                }
            }
        }


        public DeliveryAddress Destination
        {
            get
            {
                return _Destination;
            }
            set
            {
                _Destination = value;
            }
        }
        public virtual int EstimatedCost
        {
            get
            {
                return (int)_DeliveryFee + (_Weight * 5);
            }
        }
        #endregion

        #region Constructors
        public Shipment(string trackingCode)

        {
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            this.TrackingCode = trackingCode;
            Destination = default(DeliveryAddress);
        }
        public Shipment(string trackingCode, string description, int weight, double deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }


        #endregion

        #region Methods
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee < 0)
            {
                Console.WriteLine("DeliveryFee must be greater than 0");
            }
            else
            {
                DeliveryFee = (double)newFee;
            }
        }
        public void PrintShipment()
        {
            Console.WriteLine("Shipment Details:".ToUpper());
            Console.WriteLine($"TrackingCode: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"DeliveryFee: {DeliveryFee}");
            Console.WriteLine($"EstimatedCost: {EstimatedCost}");
            Console.Write("Destination: ");
            Destination.GetfullAddress();
        }
        #endregion
    }
}
