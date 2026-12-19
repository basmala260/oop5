using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace oop5
{
    internal static  class ShipmentExtensions
    {
       public static string GetSummary(this Shipment shipment)
        {
            string summary= $"{shipment.TrackingCode} |{shipment.GetType().Name.Replace("Shipment", "")}| " +
                $"{ shipment.Weight} KG |{ shipment.Status} ";
            return summary;
        }
        public static bool IsDelivered(this Shipment shipment)
        {
            if ( shipment!=null &String.Equals(shipment.Status.ToUpper(), "Delivered"))
                
            {
                return true;
            }
            return false;
        }
    }
}
