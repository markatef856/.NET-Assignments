using System;

namespace OOP_Session05
{
    public abstract partial class Shipment
    {
        protected string _TrackingStatus;

        public string TrackingStatus
        {
            get { return _TrackingStatus; }
            protected set { _TrackingStatus = value; }
        }

        // Declaration of the partial method
        partial void OnTrackingStatusChanged(string newStatus);

        public virtual string GetTrackingStatus()
        {
            return _TrackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
            {
                Console.WriteLine("Tracking status cannot be empty.");
                return;
            }

            _TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }
    }
}