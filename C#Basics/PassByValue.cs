using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Basics
{
    internal class PassByValue
    {
        int x = 10;
        int y = 20;
        public void PassByValueMethod()
        {
            Console.WriteLine($"Before PassByValue: x = {x}, y = {y}");
            
            PassByValueMethod(x, y);
            Console.WriteLine($"After PassByValue: x = {x}, y = {y}");
        }
        static void PassByValueMethod(int a, int b)
        {
            a = 100;
            b = 200;
            Console.WriteLine($"Inside PassByValueMethod: a = {a}, b = {b}");
        }

    }
}
