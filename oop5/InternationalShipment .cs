using oop5;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop5
{
    internal class InternationalShipment : Shipment, IInsurable
    {
        #region fileds
        private string destinationcountry;
        private decimal customsfee;
        #endregion

        #region constructor
        public InternationalShipment(string? trackingCode, string description,
           decimal weight, decimal deliveryFee, DeliveryAddress destination
           ,string status,string country , decimal cusfee )
     : base(trackingCode, description, weight, deliveryFee, destination, status)
        {
            destinationcountry = country;
            customsfee = cusfee;

        }
        public InternationalShipment() { }
        #endregion

        #region property
        string Status { get; set; }
        public string DestinationCountry
        {
            get
            {
                return destinationcountry;
            }
            set
            {
                if (!(string.IsNullOrWhiteSpace(value) || string.IsNullOrEmpty(value)))
                {
                    destinationcountry = value;
                }
            }
        }
        public decimal CustomsFee
        {
            get
            {
                return customsfee;
            }
            set
            {
                if(value >= 0)
                {
                    customsfee = value;
                }
            }
        }
        public override decimal EstimatedCost
        {
            get
            {
               return  DeliveryFee + (Weight * 5) +CustomsFee;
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
            Console.WriteLine($"destination country: {DestinationCountry}");
            Console.WriteLine($"customer fee: {CustomsFee}");
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine(DestinationCountry);
            Console.WriteLine(CustomsFee);
        }
        public decimal CalculateInsurance()
        {
            return 0.12m * EstimatedCost;
        }

        #endregion
    }
}
