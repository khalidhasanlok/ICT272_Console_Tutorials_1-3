using System;
using System.Linq;   // needed for Max(), Min() and Sum()

namespace Tutorial3Ex3
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] myNumbers = { 5, 1, 8, 9 };
            Console.WriteLine(myNumbers.Max());  // largest value
            Console.WriteLine(myNumbers.Min());  // smallest value
            Console.WriteLine(myNumbers.Sum());  // sum of myNumbers
            Console.WriteLine(myNumbers.Average()); // average value
            Console.ReadKey();
        }
    }
}
