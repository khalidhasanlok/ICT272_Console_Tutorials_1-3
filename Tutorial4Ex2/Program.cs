using System;

namespace Tutorial4Ex2
{
    class Person
    {
        // Properties of the Person class
        public string Name { get; set; }
        public int Age { get; set; }

        // Constructor to initialize the Person object
        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }

    class Program
    {
        static void Main()
        {
            // Create an object person1 with name "Alex" and age 20
            Person person1 = new Person("Alex", 20);

            // Print the name and age of person1
            Console.WriteLine("Name: " + person1.Name);
            Console.WriteLine("Age: " + person1.Age);
            Console.ReadKey();
        }
    }
}
