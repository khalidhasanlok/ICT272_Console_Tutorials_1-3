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

            // Change 2: division, with a check for dividing by zero
            if (b != 0)
            {
                double quotient = (double)a / b;
                Console.WriteLine("The quotient is: " + quotient);
            }
            else
            {
                Console.WriteLine("Cannot divide by zero.");
            }

            Console.Read();
        }
    }
}
