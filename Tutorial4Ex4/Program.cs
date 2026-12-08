using System;
using System.Collections.Generic;  // Required for List

namespace Tutorial4Ex4
{
    // Define the Product class
    class Product
    {
        // Properties of the Product class
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        // Constructor to initialize the Product object
        public Product(int productId, string name, decimal price)
        {
            ProductId = productId;
            Name = name;
            Price = price;
        }

        // Method to display product information using concatenation
        public void DisplayProductInfo()
        {
            Console.WriteLine("Product ID: " + ProductId + ", Name: " + Name + ", Price: $" + Price);
        }
    }

    class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        // List in the Customer class to hold multiple products (the shopping list).
        // The tutorial calls it shopList in one picture and Products in Main,
        // so it is named Products here to match the Main method.
        public List<Product> Products = new List<Product>();

        public Customer(int id, string name, string email)
        {
            Id = id;
            Name = name;
            Email = email;
        }

        // Displays the customer information and the shopping list of products
        public void DisplayCustomerInfo()
        {
            Console.WriteLine("ID: " + Id);
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Email: " + Email);
            Console.WriteLine("Shopping list:");
            foreach (Product p in Products)
            {
                p.DisplayProductInfo();
            }
            Console.WriteLine("Total: $" + GetTotal());
        }

        // Change 1: work out the total price of the shopping list
        public decimal GetTotal()
        {
            decimal total = 0;
            foreach (Product p in Products)
            {
                total = total + p.Price;
            }
            return total;
        }
    }

    class Program
    {
        static void Main()
        {
            // Create two Customer objects
            Customer Cust1 = new Customer(1, "John Doe", "john.doe@example.com");
            Customer Cust2 = new Customer(2, "Jane Smith", "jane.smith@example.com");

            // Create Product objects
            Product product1 = new Product(101, "Laptop", 999.99m);
            Product product2 = new Product(102, "Smartphone", 599.49m);
            Product product3 = new Product(103, "Headphones", 79.99m);

            // Add products to Customer 1
            Cust1.Products.Add(product1);
            Cust1.Products.Add(product2);

            // Add a product to Customer 2
            Cust2.Products.Add(product3);

            // Display information about both customers and their products
            Console.WriteLine("Customer 1 Information:");
            Cust1.DisplayCustomerInfo();
            Console.WriteLine(); // Blank line for separation

            Console.WriteLine("Customer 2 Information:");
            Cust2.DisplayCustomerInfo();
            Console.ReadKey();
        }
    }
}
