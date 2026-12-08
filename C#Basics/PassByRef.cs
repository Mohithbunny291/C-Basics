using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Basics
{
    internal class PassByRef
    {
        int x = 10;
        int y = 20;
        public void PassByRefMethod()
        {
            Console.WriteLine($"Before PassByRef: x = {x}, y = {y}");

            PassByRefMethod(ref x, ref y);
            Console.WriteLine($"After PassByRef: x = {x}, y = {y}");
        }
        static void PassByRefMethod(ref int a, ref int b)
        {
            a = 100;
            b = 200;
            Console.WriteLine($"Inside PassByRefMethod: a = {a}, b = {b}");
        }
    }
}
