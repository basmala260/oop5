using oop5;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop5
{
    internal abstract class Shipment : ITrackable
    {
        #region private fields
        private string? trackingcode;
        private string? description;
        private decimal weight;
        private decimal deliveryfee;
        private DeliveryAddress destination;
        private DeliveryAddress address;

        public static int TotalShipmentsCreated;

        #endregion


        #region constructor
        /* Each constructor must initialize the object with valid data:
             * validation in main method(before passing value to constructor)
        */
        public Shipment(string? code)
        {
            trackingcode = code;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            destination = default;
            TotalShipmentsCreated++;

        }
        //===================================
        public Shipment(string? trackingCode, string? description, decimal weight,
           decimal deliveryFee, DeliveryAddress destination, string city, string street,
           int buildingNumber)
        {
            this.trackingcode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
            TotalShipmentsCreated++;
        }
        //===================================
        public Shipment(string? trackingCode, string? description, decimal weight,
           decimal deliveryFee, DeliveryAddress destination, string status)
        {
            this.trackingcode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            Status = status;
            TotalShipmentsCreated++;
        }
        //==============================
        public Shipment() { TotalShipmentsCreated++; }
        
        //=============================
          static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized ");
        }
        //============================
        #endregion


        #region property

        public string Status { get; set; }
        //====================TrackingCode================
        public string? TrackingCode
        {
            get
            {
                return trackingcode;
            }
        }
        //====================Description===================
        public string? Description
        {
            get
            {
                return description;
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }

        }
        //===================weight=======================
        public decimal Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }

        //==================DeliveryFee==================
        public decimal DeliveryFee
        {
            get { return deliveryfee; }
            private set
            {
                if (value > 0)
                    deliveryfee = value;
            }
        }
        //==============destination===============
        public DeliveryAddress Destination
        {
            get
            {
                return destination;
            }
            set
            {
                destination = value;
            }
        }
        //=============estimatedcost=================
        public abstract decimal EstimatedCost { get; }
        #endregion

        #region method
        public decimal UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                deliveryfee = newFee;
            }
            return deliveryfee;
        }

        public abstract void PrintShipment();

        public void update_weight(decimal newweight)
        {
            Weight = newweight;
            Console.WriteLine(Weight);

        }

        public void update_weight(decimal newweight, decimal extra)
        {
            Weight = newweight + extra;
            Console.WriteLine(Weight);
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

        public Shipment CopyShipment()
        {
            return (Shipment)this.MemberwiseClone();
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }

        public  Shipment DeepCopy()
        {
            return new StandardShipment(
                this.trackingcode,
                this.description,
                this.weight,
                this.deliveryfee,
        // fields of deliveryaddress is private 
                this.destination = address.DeepCopy(),
                this.Status
            );
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        #endregion


    }
}
