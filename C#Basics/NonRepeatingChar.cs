using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Basics
{
    internal class NonRepeatingChar
    {
        public void NonRepeatingCharMethod()
        {
            Console.Write("Enter a string: ");
            string str = Console.ReadLine().ToLower();
            Console.WriteLine(str);

            Dictionary<char, int> freq = new Dictionary<char, int>();

            foreach (char ch in str)
            {
                if (freq.ContainsKey(ch))
                    freq[ch]++;
                else
                    freq[ch] = 1;
            }

            bool found = false;

            foreach (char ch in str)
            {
                if (freq[ch] == 1)
                {
                    Console.WriteLine("First non-repeating character: " + ch);
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("No non-repeating character found.");
            }
        }
    }
}
