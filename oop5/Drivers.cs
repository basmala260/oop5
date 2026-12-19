using System;
using System.Collections.Generic;
using System.Text;

namespace oop5
{
    internal class Drivers
    {
        public Drivers(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }

        int DriverId { get; set; }
        string FullName { get; set; }
        string PhoneNumber { get; set; }


    }
}
