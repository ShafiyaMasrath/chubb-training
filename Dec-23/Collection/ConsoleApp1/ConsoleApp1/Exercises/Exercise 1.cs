using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Exercises
{
    internal class Exercise_1
    {
        List<Product> products = new List<Product>()
       {
            new Product { Id = 101, Name = "Laptop", Price = 55000, Quantity = 10 },
            new Product { Id = 102, Name = "Mouse", Price = 800, Quantity = 25 },
            new Product { Id = 103, Name = "Keyboard", Price = 1500, Quantity = 15 },
            new Product { Id = 104, Name = "Monitor", Price = 12000, Quantity = 3 },
            new Product { Id = 105, Name = "Webcam", Price = 3000, Quantity = 2 }
       };
        public void AddProduct(Product p)
        {
            bool exists = products.Exists(x => x.Id == p.Id);
            if (!exists)
            {
                products.Add(p);
                Console.WriteLine($"Product with ID {p.Id} added successfully.");
            }
            else
            {
                Console.WriteLine($"Product with ID {p.Id} already exists.");
            }
        }
        public void SearchProduct(int id)
        {
            Product p=products.Find(x => x.Id == id);
            if (p != null)
            {
                Console.WriteLine($"Product found: ID={p.Id}, Name={p.Name}, Price={p.Price}, Quantity={p.Quantity}");
            }
            else
            {
                Console.WriteLine($"Product with ID {id} not found.");
            }
        }
        public void UpdateQuantity(int id,int quantity)
        {
            Product p = products.Find(x => x.Id == id);
            if(p != null)
            {
                p.Quantity = quantity;
                Console.WriteLine($"Product with ID {id} updated successfully. New Quantity: {quantity}");
            }
            else
            {
                Console.WriteLine($"Product with ID {id} not found.");
            }
        }

        public void RemoveProduct(int id)
        {
            Product p = products.Find(x => x.Id == id);

            if (p != null)
            {
                products.Remove(p);
                Console.WriteLine("Product removed successfully");
            }
            else
            {
                Console.WriteLine("Product not found");
            }
        }
        public void LowStockProducts()
        {
            foreach (Product p in products)
            {
                if (p.Quantity < 5)
                {
                    Console.WriteLine($"{p.Id} {p.Name} {p.Price} {p.Quantity}");
                }
            }
        }
        public void TotalInventoryValue()
        {
            double total = 0;

            foreach (Product p in products)
            {
                total = total + (p.Price * p.Quantity);
            }

            Console.WriteLine("Total Inventory Value: " + total);
        }
        public void MostExpensiveProduct()
        {
            Product expensive = products[0];

            foreach (Product p in products)
            {
                if (p.Price > expensive.Price)
                {
                    expensive = p;
                }
            }

            Console.WriteLine($"Most Expensive Product: {expensive.Name}");
            Console.WriteLine($"Price: {expensive.Price}");
        }




    }
}
