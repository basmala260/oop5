using oop5;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop5
{
    internal class StandardShipment : Shipment, IInsurable
    {
        #region fields
        public StandardShipment(string? trackingCode, string? description,
     decimal weight, decimal deliveryFee, DeliveryAddress destination,string status)
     : base(trackingCode, description, weight, deliveryFee, destination,status)
        {
        }
        #endregion

        #region property
        public override decimal EstimatedCost
        {
            get { 
             return DeliveryFee + (Weight* 5);
            }
        }
        #endregion

        #region method
        public override void PrintShipment()
        {
            Console.WriteLine($"tracking code: {TrackingCode}");
            Console.WriteLine($"description: {Description}");
            Console.WriteLine($"weight: {Weight}");
            Console.WriteLine($"delivery fee: {DeliveryFee}");
            Console.WriteLine($"destination: {Destination}");
            Console.WriteLine($"estimated cost: {EstimatedCost}");
        }

       public decimal CalculateInsurance()
        {
            return 0.05m * EstimatedCost;
        }

        #endregion
    }
}
