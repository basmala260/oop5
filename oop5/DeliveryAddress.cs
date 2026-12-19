using oop5;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop5
{
    internal struct DeliveryAddress
    {
        #region fields
        private string city;
        private string street;
        private int buildingNumber;
        #endregion

        #region constructor
        public DeliveryAddress(string cit, string str, int number)
        {
            city = cit;
            street = str;
            buildingNumber = number;
        }
        #endregion


        #region method
        public string GetFullAddress()
        {
            return $"city:{city}  street{street} buildingnumber: {buildingNumber}";
        }
        #endregion

        public DeliveryAddress DeepCopy()
        {
            return new DeliveryAddress
                (
                this.city,
                this.street,
                this.buildingNumber
                );
        }

        #region set,get
        public string ReturnCity()
        {
            return city;
        }

        public void setCity(string city)
        {
            this.city = city;
        }
        #endregion


    }
}

