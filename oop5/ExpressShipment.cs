using oop5;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop5
{
    internal class ExpressShipment : Shipment , IInsurable
    {   
        #region field
        private decimal extrafee;
        #endregion

        #region constructor
        public ExpressShipment(string? trackingCode, string? description,
            decimal weight, decimal deliveryFee, DeliveryAddress destination,
            string status,decimal extra)
            : base(trackingCode, description, weight, deliveryFee, destination, status)
        {
            if (extra >= 0)
            {
                extrafee = extra;
            }
        }
        #endregion

        #region property
    
        public decimal ExtraFee
        {
            get
            {
                return extrafee;
            }
            set
            {
                if (value >= 0)
                {
                    extrafee = value;
                }
            }
        }
        public  override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + extrafee;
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
            Console.WriteLine($"extra fee:{ExtraFee}");
        }
        public decimal CalculateInsurance()
        {
            return 0.08m * EstimatedCost;
        }

        #endregion
    }
}
