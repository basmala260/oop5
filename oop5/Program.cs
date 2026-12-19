using System.Reflection;

namespace oop5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*#region  th_question1
              /*
               * 1)copy reference of another object and become one
               * object(reference)with two names
               * 
               * 2)no,because they share the same reference 
               * create new object by adding new keyword
               * 
               * 3)copy object:copy values of object 
               *   create two independent objects with same values
               * copy reference: two copies allocate to
               *   the same object in memory (same reference)
            #endregion
            */

            /*#region th_question2
            /*
             * 1)shallow copy:create object with same values (value type), same reference of
             * (reference type)(not deep copy)
             * 
             * 2)deep copy: create object with same values but different references
             * (two independent objects)
             * 
             * 3)object share reference of the another object (not independent)
             * 
             * 4)create new object with new reference independent from others
             * 
             * 5)when use collection deep copy is safer than shallow copy
       
            #endregion
            */

            /*#region th_question3
            /*
             * 1)static field:all objects share same copy in memory
             *              not related to one object, related to class
             * instance field:related to one object
             *              every object has different copy for it
             *      
             * 2)static method:call by classs
             *                 method related to the class not object
             *   static method cann't access instance instance fields
             *   
             * 3)static constructor:initialize static fields in class
             *            implement once before using  class
             *            
             * 4)static class:can't instantiated
             *                contain static method
             *                don't conatain instance fields
             *   no, can't create object
             *   
            #endregion*/

            /*#region th_question4
            /*
             * 1)Extension Method: add method for existing class without updating on class
             * 
             * 2)this
             * 
             * 3)in static class (not original class)
             * 
             * 4)can't access private fields , access public 

            #endregion*/

            /*#region th_question5
            /*
             * 1)partial class: class divided into parts , compiler combines them into one class at compile time
             * 
             * 2)to parallel development of code
             *    use with auto generative code 
             *    
             * 3)partial method : method has implementation in another part of the same partial class
             *                    in partial class
           
            #endregion*/

            /* #region objectCopying
 //shipment is abstract class so create object with reference shipment
//two copies share same reference (one object with two names)in case of equal
//in shallow create another object share reference ( if reference type)copy value(if value type)
             Shipment sh1 = new StandardShipment("SH001",",,,",3,60,new DeliveryAddress("cairo","...",80),"ready");
             Shipment sh2 = sh1;

             Console.WriteLine("by using equal");
             Console.WriteLine("before changing status");
             Console.WriteLine(sh1.Status);
             Console.WriteLine(sh2.Status);

             sh2.Status = "deliverd";
             Console.WriteLine("====================");
             Console.WriteLine("after changing");
             Console.WriteLine(sh1.Status);
             Console.WriteLine(sh2.Status);


             Shipment sh3 = new StandardShipment("SH003", ",,,", 3, 60, new DeliveryAddress("alex", "...", 80), "deliverd");
             Shipment sh4 = sh3.CopyShipment();

             Console.WriteLine("by using method");
             Console.WriteLine("before changing");
             Console.WriteLine(sh3.Status);
             Console.WriteLine(sh4.Status);

             sh4.Status = "ready";

             Console.WriteLine("====================");
             Console.WriteLine("after changing");
             Console.WriteLine(sh3.Status);
             Console.WriteLine(sh4.Status);

             #endregion*/

            /*#region shallow copy
            Shipment sh1 = new StandardShipment("SH001", ",,,", 3, 60, new DeliveryAddress("cairo", "...", 80), "ready");
            Shipment sh2 = sh1.ShallowCopy();

            Console.WriteLine("before changing status");
            Console.WriteLine(sh1.Destination.ReturnCity());
            Console.WriteLine(sh2.Destination.ReturnCity());

            sh2.Destination.setCity("giza");
            Console.WriteLine("====================");
            Console.WriteLine("after changing");
            Console.WriteLine(sh1.Destination.ReturnCity());
            Console.WriteLine(sh2.Destination.ReturnCity());

            #endregion*/

            /*#region deepcopy
// deep copy create new object(new object) independent from another object 
            Shipment sh1 = new StandardShipment("SH001", ",,,", 3, 60, new DeliveryAddress("cairo", "...", 80), "ready");
            Shipment sh2 = sh1.DeepCopy();

            Console.WriteLine("before changing address");
            Console.WriteLine(sh1.Destination.ReturnCity());
            Console.WriteLine(sh2.Destination.ReturnCity());


            sh2.Destination.setCity("giza");


            Console.WriteLine("after changing address");
            Console.WriteLine(sh1.Destination.ReturnCity());
            Console.WriteLine(sh2.Destination.ReturnCity());

            #endregion*/

            #region partical_main
            Console.WriteLine($"number of objects before{ Shipment.TotalShipmentsCreated}");
            Shipment sh1 = new StandardShipment("SH001", ",,,", 3, 60, new DeliveryAddress("cairo", "...", 80), "ready");
            Shipment sh2 = new StandardShipment("SH002", ",,,", 3, 60, new DeliveryAddress("cairo", "...", 80), "ready");
            Console.WriteLine($"number of objects after{Shipment.TotalShipmentsCreated}");
            Console.WriteLine($"total number:{Shipment.GetTotalShipmentsCreated()}");

            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("summary of shipment1");
            ShipmentExtensions.GetSummary(sh1);
            Console.WriteLine("is delivered(shipment2)");
            ShipmentExtensions.IsDelivered(sh2);

            DeliveryUtilities.PrintSeparator();

            sh1.UpdateTrackingStatus();
           
            #endregion
        }



    }
}