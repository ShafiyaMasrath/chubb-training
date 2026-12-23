using System;
using System.Collections.Generic;
using System.Linq;

/*class Program
{
    public static void Main(string[] args)
    {
        List<int> numbers = new List<int>()
        {
            40, 10, 30, 20, 50, 20, 60
        };

        // 1. Where - Filter elements -- Language Integrated Query -- LINQ
        var filtered = numbers.Where(n => n > 30);
        Console.WriteLine("Filtered: " + string.Join(", ", filtered));

        // 2. Select - Transform elementsA
        var squares = numbers.Select(n => n * n);
        Console.WriteLine("Squares: " + string.Join(", ", squares));

        // 3. OrderBy - Ascending order
        var ascending = numbers.OrderBy(n => n);
        Console.WriteLine("Ascending: " + string.Join(", ", ascending));

        // 4. OrderByDescending - Descending order
        var descending = numbers.OrderByDescending(n => n);
        Console.WriteLine("Descending: " + string.Join(", ", descending));

        // 5. Distinct - Remove duplicates from result
        var unique = numbers.Distinct();
        Console.WriteLine("Unique: " + string.Join(", ", unique));

        // 6. Aggregate operations
        Console.WriteLine("Count: " + numbers.Count());
        Console.WriteLine("Sum: " + numbers.Sum());
        Console.WriteLine("Average: " + numbers.Average());
        Console.WriteLine("Maximum: " + numbers.Max());
        Console.WriteLine("Minimum: " + numbers.Min());

        // 7. First matching element
        Console.WriteLine("First match: " + numbers.First(n => n > 25));

        // 8. Last element
        Console.WriteLine("Last: " + numbers.Last());

        // 9. Any - Check if at least one element matches
        Console.WriteLine("Any above 50: " + numbers.Any(n => n > 50));

        // 10. All - Check if every element matches
        Console.WriteLine("All above 0: " + numbers.All(n => n > 0));

        // 11. Take - Retrieve first 3 elements
        var firstThree = numbers.Take(3);
        Console.WriteLine("Take: " + string.Join(", ", firstThree));

        // 12. Skip - Skip first 3 elements
        var remaining = numbers.Skip(3);
        Console.WriteLine("Skip: " + string.Join(", ", remaining));

        // 13. Combine multiple operations
        var result = numbers
            .Where(n => n > 20)
            .OrderByDescending(n => n)
            .Take(3);

        Console.WriteLine("Combined: " + string.Join(", ", result));
    }
}*/
using System;
using System.Collections.Generic;
using System.Linq;

/*class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Department { get; set; } = "";
    public decimal Salary { get; set; }
}
class Department
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = "";
}
class Program
{
    public static void Main(string[] args)
    {
        List<Employee> employees = new List<Employee>()
        {
            new Employee { Id = 101, Name = "Rahul", Department = "IT", Salary = 60000 },
            new Employee { Id = 102, Name = "Priya", Department = "HR", Salary = 45000 },
            new Employee { Id = 103, Name = "Amit", Department = "IT", Salary = 80000 },
            new Employee { Id = 104, Name = "Sneha", Department = "HR", Salary = 50000 },
            new Employee { Id = 105, Name = "Kiran", Department = "Finance", Salary = 70000 }
        };

        // 1. Filtering
        Console.WriteLine("IT Employees:");

        var itEmployees = employees.Where(e => e.Department == "IT");

        foreach (var emp in itEmployees)
        {
            Console.WriteLine(emp.Name);
        }

        // 2. Projection - Retrieve only names
        var names = employees.Select(e => e.Name);

        Console.WriteLine("Names: " + string.Join(", ", names));

        // 3. Sorting
        Console.WriteLine("Sorted by Salary:");

        var sorted = employees.OrderByDescending(e => e.Salary);

        foreach (var emp in sorted)
        {
            Console.WriteLine($"{emp.Name} - {emp.Salary}");
        }

        // 4. Aggregation
        Console.WriteLine("Total Salary: " + employees.Sum(e => e.Salary));

        Console.WriteLine("Average Salary: " + employees.Average(e => e.Salary));

        Console.WriteLine("Maximum Salary: " + employees.Max(e => e.Salary));

        // 5. Find a particular employee
        var employee = employees.FirstOrDefault(e => e.Id == 103);

        Console.WriteLine("Employee Found: " + employee?.Name);

        // 6. Group by Department
        var groups = employees.GroupBy(e => e.Department);

        foreach (var group in groups)
        {
            Console.WriteLine("Department: " + group.Key);

            foreach (var emp in group)
            {
                Console.WriteLine(emp.Name);
            }
        }

        // 7. Department-wise salary aggregation
        foreach (var group in groups)
        {
            Console.WriteLine($"{group.Key} - {group.Sum(e => e.Salary)}");
        }

        // 8. Top 2 highest-paid employees
        var top = employees
            .OrderByDescending(e => e.Salary)
            .Take(2);

        foreach (var emp in top)
        {
            Console.WriteLine($"{emp.Name} - {emp.Salary}");
        }

    }
}*/
using System;
using System.Collections.Generic;
using System.Linq;

class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int DepartmentId { get; set; }
}

class Department
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = "";
}

class Program
{
    public static void Main(string[] args)
    {
        List<Employee> employees = new List<Employee>()
        {
            new Employee { Id = 101, Name = "Rahul", DepartmentId = 1 },
            new Employee { Id = 102, Name = "Priya", DepartmentId = 2 },
            new Employee { Id = 103, Name = "Amit", DepartmentId = 1 },
            new Employee { Id = 104, Name = "Sneha", DepartmentId = 3 },
            new Employee { Id = 105, Name = "Kiran", DepartmentId = 5 }
        };

        List<Department> departments = new List<Department>()
        {
            new Department { DepartmentId = 1, DepartmentName = "IT" },
            new Department { DepartmentId = 2, DepartmentName = "HR" },
            new Department { DepartmentId = 3, DepartmentName = "Finance" },
            new Department { DepartmentId = 4, DepartmentName = "Marketing" }
        };

        /*var result = employees.Join(
            departments,
            e => e.DepartmentId,
            d => d.DepartmentId,
            (e, d) => new
            {
                e.Name,
                d.DepartmentName
            }
        );*/

        var result = from e in employees
                     join d in departments on e.DepartmentId equals d.DepartmentId
                     select new
                     {
                         e.Name,
                         d.DepartmentName
                     };
        foreach (var item in result)
        {
            Console.WriteLine($"{item.Name} - {item.DepartmentName}");
        }
    }
}