using System;
using System.Collections.Generic;
using System.Text;

namespace oop5
{
    internal partial class Shipment
    {
        public string Status { get; set; }

        //====================TrackingCode================
        public string? TrackingCode
        {
            get
            {
                return trackingcode;
            }
        }

        public string GetTrackingStatus()
        {
            if (Status == "Ready")
            {
                return $"Shipment {trackingcode} is Ready.";
            }
            else if (Status == "Out for Delivery")
            {
                return $"Shipment {trackingcode} is Out for Delivery.";
            }
            else if (Status == "Delivered")
            {
                return $"Shipment {trackingcode} has been Delivered.";
            }
            return Status;
        }

        public void UpdateTrackingStatus()
        {
            if (Status != null & String.Equals(Status.ToUpper(), "READY"))
            {
                Status = "OUT FOR DELIVERY";
                OnTrackingStatusChanged(Status);
            }
            else if (Status!= null & String.Equals(Status.ToUpper(), "OUT FOR DELIVERY"))
            {
                Status ="Delivered";
                OnTrackingStatusChanged(Status);
            }
    }
        }

    }

