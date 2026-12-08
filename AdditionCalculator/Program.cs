using System;

namespace AdditionCalculator
{
    class Program
    {
        // Exercise 3 (Q3): the original addition calculator, modified so it also
        // does subtraction and multiplication.
        static void Main(string[] args)
        {
            Console.WriteLine("Addition Calculator");

            // Ask the user to enter the first number
            Console.Write("Enter the first number: ");
            int a = Convert.ToInt32(Console.ReadLine());

            // Ask the user to enter the second number
            Console.Write("Enter the second number: ");
            int b = Convert.ToInt32(Console.ReadLine());

            int result = a + b;
            Console.WriteLine("The total is: " + result);

            // Modification: subtraction and multiplication
            int difference = a - b;
            Console.WriteLine("The difference is: " + difference);

            int product = a * b;
            Console.WriteLine("The product is: " + product);

            Console.Read();
        }
    }
}
