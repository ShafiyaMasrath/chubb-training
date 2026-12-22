
using System;
using System.Collections.Generic;

namespace ConsoleApp1.Exercises
{
    internal class Exercise3
    {
        Dictionary<string, List<string>> departments =
            new Dictionary<string, List<string>>()
            {
                {"IT", new List<string>() {"Rahul", "Priya", "Arjun"}},
                {"HR", new List<string>() {"Sneha", "Kiran"}},
                {"Finance", new List<string>() {"Amit", "Neha"}}
            };

        public void DisplayDepartments()
        {
            // 1. Add employee to IT
            departments["IT"].Add("Vikram");

            // 2. Remove Kiran from HR
            departments["HR"].Remove("Kiran");

            // 3. Create Marketing department
            departments.Add("Marketing",
                new List<string>() { "Ravi", "Pooja" });

            // 4. Display IT employees
            Console.WriteLine("IT Employees:");

            foreach (string employee in departments["IT"])
            {
                Console.WriteLine(employee);
            }

            // 5. Display department and employee count
            Console.WriteLine("\nDepartment Employee Count:");

            foreach (var department in departments)
            {
                Console.WriteLine(department.Key + " : " +
                    department.Value.Count);
            }

            // 6. Display all departments and employees
            Console.WriteLine("\nAll Departments:");

            foreach (var department in departments)
            {
                Console.WriteLine("\n" + department.Key);

                foreach (string employee in department.Value)
                {
                    Console.WriteLine(employee);
                }
            }
        }
    }
}
