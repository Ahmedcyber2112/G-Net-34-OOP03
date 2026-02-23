using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_OOP03.Part_01
{
    internal class Theoretical_Questions
    {
        #region Q1: Identify the type of relationship
        /*
         a) Composition: Because the departments cannot survive without the university.
         b) Association: Because the relationship is based solely on use and there is no ownership.
         c) Inheritance: Because the Dog is a type of Animal (IS-A relationship).
         d) Aggregation: Because the relationship is based on ownership, but the parts can exist independently.
         e) Dependency:  Because the relationship is temporary and only within the method.   
         */
        #endregion

        #region Q2: Answer the following questions about access modifiers and sealed
        /*
         a) Yes, the Child Class can access it even in a different Assembly (as long as it inherits from it).
         a-1) No, the Child Class cannot access it because it is private and only accessible within the same class.
         b) protected internal: It can be accessed from any class in the same Assembly or from any Child Class, even if in another Assembly.
         b-1) private protected: It can only be accessed from Child Classes within the same Assembly, but not from any class in a different Assembly.
         c) Sealed Class → Prevents any class from inheriting from it.
         c-1) Sealed Method → Prevents any Child Class from overriding it, but the class itself can still be inherited.
         d) "Yes, an object can be created from a sealed class using 'new', because 'sealed' only prevents inheritance and does not prevent instantiation.
         */
        #endregion
    }
}
