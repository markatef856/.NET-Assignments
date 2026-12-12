using System;
using System.Collections.Generic;
using System.Text;

using OOP_Session05;

namespace OOP_Session05
{
    public class DeliveryCenter
    {
        private Shipment[] shipments = new Shipment[20];
        public string CenterName { get; set; }
        public Driver Driver { get; set; }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];
                else
                    return null;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                    shipments[i] = shipment;
                else
                    continue;
                return true;
            }
            return false;
        }
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;
        }
        public void PrintTrackingStatuses()
        {
            foreach (ITrackable t in shipments)
            {
                if (t != null)
                {
                    Console.WriteLine(t.GetTrackingStatus());
                }
            }
        }
        public void CalculateInsurance()
        {
            foreach (IInsurable i in shipments)
            {
                if (i != null)
                {
                    Console.WriteLine(i.CalculateInsurance() + " EGP");
                }
            }
        }
        public void PrintAllShipments()
        {
            
            foreach (var shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    Console.WriteLine("------------------------------");
                }
            }
        }
    }
}
