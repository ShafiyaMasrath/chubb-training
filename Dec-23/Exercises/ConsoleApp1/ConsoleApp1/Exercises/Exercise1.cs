using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp1.Exercises
{
    class InventoryProduct
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
    }

    internal class Exercise1
    {
        public void Run()
        {
            List<InventoryProduct> products = new List<InventoryProduct>()
            {
                new InventoryProduct { Id=101, Name="Laptop", Category="Electronics", Price=55000, Quantity=10 },
                new InventoryProduct { Id=102, Name="Mouse", Category="Accessories", Price=800, Quantity=20 },
                new InventoryProduct { Id=103, Name="Keyboard", Category="Accessories", Price=1500, Quantity=15 },
                new InventoryProduct { Id=104, Name="Monitor", Category="Electronics", Price=12000, Quantity=5 },
                new InventoryProduct { Id=105, Name="Webcam", Category="Accessories", Price=3000, Quantity=3 },
                new InventoryProduct { Id=106, Name="Tablet", Category="Electronics", Price=25000, Quantity=8 }
            };

            Console.WriteLine("Products above 5000:");

            var above5000 = products.Where(p => p.Price > 5000);

            foreach (var p in above5000)
                Console.WriteLine(p.Name);

            Console.WriteLine("\nProduct Names:");

            var names = products.Select(p => p.Name);

            foreach (var name in names)
                Console.WriteLine(name);

            Console.WriteLine("\nSorted by Price:");

            var sorted = products.OrderByDescending(p => p.Price);

            foreach (var p in sorted)
                Console.WriteLine(p.Name + " " + p.Price);

            Console.WriteLine("\nThree Expensive Products:");

            var expensive = products.OrderByDescending(p => p.Price).Take(3);

            foreach (var p in expensive)
                Console.WriteLine(p.Name);

            Console.WriteLine("\nGroup by Category:");

            var groups = products.GroupBy(p => p.Category);

            foreach (var group in groups)
            {
                Console.WriteLine(group.Key);

                foreach (var p in group)
                    Console.WriteLine(p.Name);
            }

            Console.WriteLine("\nAverage Price:");

            Console.WriteLine(products.Average(p => p.Price));

            Console.WriteLine("\nTotal Inventory Value:");

            Console.WriteLine(products.Sum(p => p.Price * p.Quantity));

            Console.WriteLine("\nQuantity Below 5:");

            var lowStock = products.Where(p => p.Quantity < 5);

            foreach (var p in lowStock)
                Console.WriteLine(p.Name);
        }
    }
}