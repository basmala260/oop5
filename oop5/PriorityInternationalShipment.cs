using oop5;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop5
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("overrided");
        }
    }
}
