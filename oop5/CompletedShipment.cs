using System;
using System.Collections.Generic;
using System.Text;

namespace oop5
{
    internal sealed class CompletedShipment : Shipment
    {
        public override decimal EstimatedCost => throw new NotImplementedException();

        public override void PrintShipment()
        {
            Console.WriteLine("sealed class");
        }
    }
}
