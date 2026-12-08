using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Basics
{
    internal class GenericsExample
    {
        public static bool AreEqual(int a, int b)
        {
            return a.Equals(b);
        }
        public static bool AreEqualObject(object a, object b)
        {
            return a.Equals(b);
        }
        public static bool AreEqualGeneric<T>(T a, T b)
        {
            return a.Equals(b);
        }
    }
    public class AllExaples
    {

        bool equalInt = GenericsExample.AreEqual(5, 5); // true
        bool equalObject = GenericsExample.AreEqualObject(5, 5); // true, but boxing occurs
        bool equalObject2 = GenericsExample.AreEqualObject("mohith", "mohith"); // true, but boxing occurs
        bool equalGeneric = GenericsExample.AreEqualGeneric<int>(5, 5); // true, no boxing
        bool equalGeneric2 = GenericsExample.AreEqualGeneric<string>("mohith", "mohith"); // true, no boxing

        public AllExaples()
        {
            Console.WriteLine($"AreEqual: {equalInt}");
            Console.WriteLine($"AreEqualObject: {equalObject}");
            Console.WriteLine($"AreEqualObject2: {equalObject2}");
            Console.WriteLine($"AreEqualGeneric: {equalGeneric}");
        }
    }
}
