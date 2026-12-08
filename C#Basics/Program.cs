using System;
namespace C_Basics
{
    class Program
    {
        static public void Main()
        {
          
            //new ConvertClass();

            //new doAppPrimitive();

            //new GoTo();

            //new doAppControlFlow();

            //new doAppDateTime();

            //new doAppString();

            //new doAppFiles();

            //new GenericsExample();
            
            //AllExaples allExaples = new AllExaples();

            //PassByValue passByValue = new PassByValue();

            //passByValue.PassByValueMethod();

            //PassByRef passByRef = new PassByRef();

            //passByRef.PassByRefMethod();

            //int n = 10;
            //Fibonacci fibonacci = new Fibonacci();
            //Console.WriteLine("Fibonacci Series:");
            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write(fibonacci.FibonacciExamp(i)+ " ");
            //    Console.WriteLine(Math.Round(6.5));
            //    Console.WriteLine(Math.Round(11.5));


            //}

            NonRepeatingChar nonRepeatingChar = new NonRepeatingChar();
            nonRepeatingChar.NonRepeatingCharMethod();

            ReverseString reverseString = new ReverseString();
            string input = "Hello, World!";
            string reversed = reverseString.ReverseStringMethod(input);
            Console.WriteLine($"Original: {input}");
            Console.WriteLine($"Reversed: {reversed}");

        }

    }
    
}

