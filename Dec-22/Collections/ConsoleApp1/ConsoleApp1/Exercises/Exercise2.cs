
using System;
using System.Collections.Generic;

namespace ConsoleApp1.Exercises
{
    internal class Exercise2
    {
        Dictionary<string, int> products = new Dictionary<string, int>()
        {
            {"Laptop", 50000},
            {"Mouse", 500},
            {"Keyboard", 1000},
            {"Monitor", 12000},
            {"Printer", 8000}
        };

        public void DisplayProducts()
        {
            // 1. Add Webcam
            products.Add("Webcam", 3000);

            // 2. Update Laptop price
            products["Laptop"] = 52000;

            // 3. Remove Mouse
            products.Remove("Mouse");

            // 4. Display Monitor price
            Console.WriteLine("Monitor Price: " + products["Monitor"]);

            // 5. Check whether Printer exists
            Console.WriteLine("Printer Exists: " + products.ContainsKey("Printer"));

            // 6. TryAdd another Keyboard
            bool added = products.TryAdd("Keyboard", 1500);
            Console.WriteLine("Keyboard Added: " + added);

            // 7. Retrieve Printer price
            if (products.TryGetValue("Printer", out int price))
            {
                Console.WriteLine("Printer Price: " + price);
            }
            else
            {
                Console.WriteLine("Printer not found");
            }

            // 8. Display all products
            Console.WriteLine("\nAll Products:");

            foreach (var product in products)
            {
                Console.WriteLine(product.Key + " : " + product.Value);
            }

            // 9. Display total products
            Console.WriteLine("Total Products: " + products.Count);
        }

        
    }
}
