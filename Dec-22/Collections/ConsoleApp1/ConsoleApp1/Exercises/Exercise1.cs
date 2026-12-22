
using System;
using System.Collections.Generic;

namespace ConsoleApp1.Exercises
{
    internal class Exercise1
    {
        public void ListNames()
        {
            {
                List<string> names = new List<string>()
            {
                "Rahul", "Priya", "Arjun", "Sneha", "Kiran"
            };

                // Add names
                names.Add("Rohit");
                names.Add("Anjali");

                // Insert at index 2
                names.Insert(2, "Vikram");

                // Remove a name
                names.Remove("Arjun");

                // Check if name exists
                Console.WriteLine(names.Contains("Sneha"));

                // Sort names alphabetically
                names.Sort();

                // Display all names
                for (int i = 0; i < names.Count; i++)
                {
                    Console.WriteLine(names[i]);
                }

                // Display total names
                Console.WriteLine("Total names: " + names.Count);
            }
        }
    }
}

