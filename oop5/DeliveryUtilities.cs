using System;
using System.Collections.Generic;
using System.Text;

namespace oop5
{
    internal  static class DeliveryUtilities
    {
        public static void PrintSeparator()
        {
            for(int i = 0; i < 15; i++)
            {
                Console.Write("=");
            }
        }
        public static void PrintSystemTitle()
        {
            Console.WriteLine("Delivery Center");
        }
    }
}
