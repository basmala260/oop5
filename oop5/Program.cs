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

            #region th_question5
            /*
             * 1)partial class: class divided into parts , compiler combines them into one class at compile time
             * 
             * 2)to parallel development of code
             *    use with auto generative code 
                 *    
                 * 3)partial method : method has implementation in another part of the same partial class
                 *                    in partial class
                 *                    compiler removes the call when it has no implementation 
             */
            #endregion
        }
    }
}