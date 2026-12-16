using OOP_Session05;
using System;

namespace OOP_Session05
{
    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            if (shipment == null)
                return string.Empty;

            string shipmentType = shipment.GetType().Name.Replace("Shipment", "");
            return $"{shipment.TrackingCode} | {shipmentType} | {shipment.Weight} KG | {shipment.GetTrackingStatus()}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            if (shipment == null)
                return false;

            string status = shipment.GetTrackingStatus();
            return !string.IsNullOrWhiteSpace(status) &&
                   status.Contains("Delivered", StringComparison.OrdinalIgnoreCase);
        }
    }
}