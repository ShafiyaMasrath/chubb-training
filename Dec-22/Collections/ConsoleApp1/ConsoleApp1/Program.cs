using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Collections;
using ConsoleApp1.Exercises;
public class Program
    {
        public static void Main(string[] args)
        {

            Console.WriteLine("Hello, World!");
            ArrayList items = new ArrayList();
            items.Add(100);
            items.Add(300);
            //unboxing
            int firstItem = (int)items[0];
            int secondItem = (int)items[1];
        //refernce type casting
        items.Add("Shafiya");
        string name = (string)items[2];
        Console.WriteLine("First Item: " + firstItem);
            Console.WriteLine("Second Item: " + secondItem);
            Console.WriteLine("Name: " + name);
            
                List<int> numbers = new List<int>()
        {
            10, 20, 30, 40, 50
        };

                // Add
                numbers.Add(60);

                // Add multiple values
                numbers.AddRange(new int[] { 70, 80 });

                // Insert at index 2
                numbers.Insert(2, 25);

                // Access an element
                Console.WriteLine(numbers[0]);

                // Update an element
                numbers[0] = 100;

                // Remove by value
                numbers.Remove(30);

                // Remove by index
                numbers.RemoveAt(1);

                // Check if a value exists
                Console.WriteLine(numbers.Contains(40));

                // Find index
                Console.WriteLine(numbers.IndexOf(40));

                // Count
                Console.WriteLine(numbers.Count);

                // Capacity
                Console.WriteLine(numbers.Capacity);

                // Sort
                numbers.Sort();

                // Reverse
                numbers.Reverse();

                // Display all values
                foreach (int number in numbers)
                {
                    Console.WriteLine(number);
                }

                for (int i = 2; i < numbers.Count; i++)
                {

                }

                // Clear the list
                numbers.Clear();
        Dictionary<int, string> employees = new Dictionary<int, string>();

        // 1. Add elements
        employees.Add(101, "Rahul");
        employees.Add(102, "Priya");
        employees.Add(103, "Arjun");
        employees.Add(104, "Sneha");

        // 2. Access by key
        Console.WriteLine(employees[102]);

        // 3. Update a value
        employees[102] = "Anjali";

        // 4. Remove an element
        employees.Remove(103);

        // 5. Check if a key exists
        Console.WriteLine(employees.ContainsKey(101));

        // 6. Check if a value exists
        Console.WriteLine(employees.ContainsValue("Rahul"));

        // 7. Add without throwing a duplicate key exception
        bool added = employees.TryAdd(101, "Kiran");
        Console.WriteLine("Added: " + added);

        // 8. Safely retrieve a value
        if (employees.TryGetValue(999, value: out string? n))
        {
            Console.WriteLine(n);
        }
        else
        {
            Console.WriteLine("Employee not found");
        }

        // 9. Display all keys
        foreach (int key in employees.Keys)
        {
            Console.WriteLine(key);
        }

        // 10. Display all values
        foreach (string value in employees.Values)
        {
            Console.WriteLine(value);
        }

        // 11. Display all key-value pairs
        foreach (var emp in employees)
        {
            Console.WriteLine($"{emp.Key} - {emp.Value}");
        }

        // 12. Count elements
        Console.WriteLine(employees.Count);

        // 13. Clear all elements
        employees.Clear();

        Console.WriteLine(employees.Count);
        Exercise1 ex = new Exercise1();
        ex.ListNames();
        Exercise2 ex2 = new Exercise2();
        ex2.DisplayProducts();
        Exercise3 ex3 = new Exercise3();
        ex3.DisplayDepartments();
    }
        }


    
    