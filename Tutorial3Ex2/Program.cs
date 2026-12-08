using System;

namespace Tutorial3Ex2
{
    class Program
    {
        static void Main(string[] args)
        {
            // Array of five subjects, accessed by index number
            string[] subjects = { "Web Design and Development", "Artificial Intelligence",
                                  "Professional Ethics", "IT Project", "Database Systems" };
            Console.WriteLine(subjects[0]);
            Console.WriteLine(subjects[1]);
            Console.WriteLine(subjects[2]);
            Console.WriteLine(subjects[3]);
            Console.WriteLine(subjects[4]);
            Console.ReadKey();
        }
    }
}
