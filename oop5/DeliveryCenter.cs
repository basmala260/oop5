
using oop5;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace oop5
{
    internal class DeliveryCenter
    {
        #region fields
        private Shipment?[] shipments = new Shipment?[20];
        public Drivers driver { get; set; }
        private string centername { get; set; }
        #endregion
        #region property
        public string CenterName
        {
            get
            {
                return centername;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    centername = value;
                }
            }
        }
        #endregion

        #region indexer
        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= shipments.Length)
                {
                    return null;
                }
                return shipments[index];
            }

            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment? this[string? trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i]?.TrackingCode != null && shipments[i]?.TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }
                return null;
            }
        }
        #endregion

        #region method
        public bool AddShipment(Shipment? shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string? trackingcode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i]?.TrackingCode != null && shipments[i]?.TrackingCode == trackingcode)
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i].PrintShipment();
                }

            }
        }

        public void PrintTrackingStatuses()
        {
            foreach (ITrackable ? track in shipments)
            {
                if (track != null)
                {
                   Console.WriteLine(track.GetTrackingStatus());
                }
            }
        }

        public void PrintInsurance()
        {
            foreach (IInsurable? insur in shipments)
            {
                if (insur != null)
                {
                    Console.WriteLine(insur.CalculateInsurance());
                }
            }
        }
        #endregion
    }
    }
      


 

   
