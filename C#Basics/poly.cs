using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Basics
{
    internal class poly
    {
        class baseClass
        {
            public void Hi()
            {
                Console.WriteLine("BaseClass");
            }
        }
        class subClass : baseClass
        {
            new public void SHi()
            {
                Console.WriteLine("SubClass");
            }
        }
    }
}
