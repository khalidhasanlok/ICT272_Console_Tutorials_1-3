using System;

namespace Average
{
    class Program
    {
        static void Main(string[] args)
        {
            // Exercise 1 (Q3): the while loop from the tutorial rewritten as a for loop.
            // The counter is declared, checked and increased in one line.
            int total = 0;
            for (int gradecounter = 1; gradecounter <= 5; gradecounter++)
            {
                Console.Write("Enter the grade: ");
                int grade = Convert.ToInt32(Console.ReadLine());
                total = total + grade;
            }

            // The tutorial code prints the total; dividing by 5 gives the real average.
            double average = total / 5.0;
            Console.WriteLine("The total of the grades is: " + total);
            Console.WriteLine("The average of the class is: " + average);
            Console.ReadKey();
        }
    }
}
