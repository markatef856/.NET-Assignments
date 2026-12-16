using OOP_Session05;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session05
{
    public abstract partial class Shipment : ITrackable, IInsurable
    {
        #region StaticFields
        public static int TotalShipmentsCreated = 0;
        #endregion

        #region PrivateFields
        private string _TrackingCode;
        private string _Description;
        private double _Weight;
        private double _DeliveryFee;
        private DeliveryAddress _Destination;
        #endregion

        #region PublicProperties
        public string TrackingCode
        {
            get { return _TrackingCode; }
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
            get { return _Description; }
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

        public double Weight
        {
            get { return _Weight; }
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
            get { return _DeliveryFee; }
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
            get { return _Destination; }
            set { _Destination = value; }
        }

        public abstract double EstimatedCost { get; }
        #endregion

        #region Constructors
        public Shipment()
        {
            TotalShipmentsCreated++;
        }

        public Shipment(string trackingCode)
        {
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            this.TrackingCode = trackingCode;
            Destination = default(DeliveryAddress);
            TotalShipmentsCreated++;
        }

        public Shipment(string trackingCode, string description, double weight, double deliveryFee)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            TotalShipmentsCreated++;
        }

        public Shipment(string trackingCode, string description, double weight, double deliveryFee, int BuildingNumber, string street, string city)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = new DeliveryAddress(BuildingNumber, street, city);
            TotalShipmentsCreated++;
        }
        #endregion

        #region Methods
        public abstract Shipment CopyShipment();
        public abstract Shipment DeepCopy();
        
        public abstract string CalculateInsurance();
        public abstract void PrintShipment();
        static Shipment()
        {
            Console.WriteLine("Shipment System Initialized");
        }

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

        public virtual void UpdateWeight(double NewWeight)
        {
            if (NewWeight < 0)
            {
                Console.WriteLine("Weight must be greater than 0");
            }
            else
            {
                Weight = NewWeight;
            }
        }

        public virtual void UpdateWeight(double NewWeight, double Packing)
        {
            if (NewWeight < 0 || Packing < 0)
            {
                Console.WriteLine("Weight and Packing must be greater than 0");
            }
            else
            {
                Weight = NewWeight + Packing;
            }
        }

        // Implementation of the partial method declared in Shipment.Tracking.cs
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }
        #endregion
    }
}