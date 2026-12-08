using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Basics
{
    internal class Fibonacci
    {
        public int FibonacciExamp(int n)
        {
            if (n == 0) return 0;
            if (n == 1) return 1;

            return FibonacciExamp(n - 1) + FibonacciExamp(n - 2);
        }
    }
}
