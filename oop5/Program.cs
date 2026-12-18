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

            #region th_question2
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
             */
            #endregion
        }
    }
}