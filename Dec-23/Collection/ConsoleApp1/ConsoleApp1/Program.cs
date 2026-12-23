/*using System;
using System.Collections;

class Program
{
    public static void Main(string[] args)
    {
        Hashtable employees = new Hashtable();

        // 1. Add elements
        employees.Add(101, "Rahul");
        employees.Add(102, "Priya");
        employees.Add(103, "Arjun");

        // 2. Add different data types
        employees.Add("Department", "IT");
        employees.Add("Active", true);

        // 3. Access a value with casting
        string name = (string)employees[101]!;
        Console.WriteLine(name);

        // 4. Update a value
        employees[102] = "Anjali";

        // 5. Remove an element
        employees.Remove(103);

        // 6. Check if a key exists
        Console.WriteLine(employees.ContainsKey(101));

        // 7. Check if a value exists
        Console.WriteLine(employees.ContainsValue("Rahul"));

        // 8. Safely add an element
        if (!employees.ContainsKey(104))
        {
            employees.Add(104, "Sneha");
        }

        // 9. Display all keys
        foreach (var key in employees.Keys)
        {
            Console.WriteLine(key);
        }

        // 10. Display all values
        foreach (var value in employees.Values)
        {
            Console.WriteLine(value);
        }

        // 11. Display key-value pairs
        foreach (DictionaryEntry emp in employees)
        {
            Console.WriteLine($"{emp.Key} - {emp.Value}");
        }

        // 12. Count elements
        Console.WriteLine(employees.Count);

        // 13. Clear all elements
        employees.Clear();
    }
}*/



/*using System;
using System.Collections.Generic;

class Program
{
    public static void Main(string[] args)
    {
        HashSet<int> numbers = new HashSet<int>()
        {
            10, 20, 30, 40
        };

        // Add
        numbers.Add(50);

        // Add duplicate - returns False
        Console.WriteLine(numbers.Add(20));

        // Remove
        numbers.Remove(30);

        // Search
        Console.WriteLine(numbers.Contains(40));

        // Count
        Console.WriteLine(numbers.Count);

        // Display
        foreach (int n in numbers)
        {
            Console.WriteLine(n);
        }

        // Union
        HashSet<int> other = new HashSet<int>()
        {
            40, 50, 60, 70
        };

        numbers.UnionWith(other);

        numbers.IntersectWith(other);

        numbers.ExceptWith(other);

        Console.WriteLine(string.Join(", ", numbers));
    }
}*/


/*using System;
using System.Collections.Generic;

class Program
{
    public static void Main(string[] args)
    {
        Stack<int> numbers = new Stack<int>();

        numbers.Push(10);
        numbers.Push(20);
        numbers.Push(30);
        numbers.Push(40);

        Console.WriteLine("Stack: " + string.Join(", ", numbers));

        Console.WriteLine("Peek: " + numbers.Peek()); // 40 -- read the element

        Console.WriteLine("After Peek: " + string.Join(", ", numbers));

        Console.WriteLine("Popped: " + numbers.Pop()); // 40 -- read the element and remove

        Console.WriteLine("After Pop: " + string.Join(", ", numbers));

        Console.WriteLine("Contains 20: " + numbers.Contains(20));

        Console.WriteLine("Count: " + numbers.Count);

        numbers.Push(50);

        Console.WriteLine("After Push: " + string.Join(", ", numbers));

        numbers.Clear();

        Console.WriteLine("After Clear - Count: " + numbers.Count);
        Queue<int> numbers = new Queue<int>();

        // Add elements
        numbers.Enqueue(10);
        numbers.Enqueue(20);
        numbers.Enqueue(30);
        numbers.Enqueue(40);

        Console.WriteLine("Queue: " + string.Join(", ", numbers));

        // Read first element
        Console.WriteLine("Peek: " + numbers.Peek());

        // Remove first element
        Console.WriteLine("Removed: " + numbers.Dequeue());

        Console.WriteLine("Queue: " + string.Join(", ", numbers));

        // Search
        Console.WriteLine("Contains 20: " + numbers.Contains(20));

        // Count
        Console.WriteLine("Count: " + numbers.Count);

        // Add another element
        numbers.Enqueue(50);

        Console.WriteLine("Queue: " + string.Join(", ", numbers));

        // Clear
        numbers.Clear();

        Console.WriteLine("Count: " + numbers.Count);
    }

    }


    // google --- amazon --- flipkart --- stackoverflow -- history object of browser
}
*/

/*using System;
using System.Collections.Generic;

class Program
{
    public static void Main(string[] args)
    {
        Queue<int> numbers = new Queue<int>();

        // Add elements
        numbers.Enqueue(10);
        numbers.Enqueue(20);
        numbers.Enqueue(30);
        numbers.Enqueue(40);

        Console.WriteLine("Queue: " + string.Join(", ", numbers));

        // Read first element
        Console.WriteLine("Peek: " + numbers.Peek());

        // Remove first element
        Console.WriteLine("Removed: " + numbers.Dequeue());

        Console.WriteLine("Queue: " + string.Join(", ", numbers));

        // Search
        Console.WriteLine("Contains 20: " + numbers.Contains(20));

        // Count
        Console.WriteLine("Count: " + numbers.Count);

        // Add another element
        numbers.Enqueue(50);

        Console.WriteLine("Queue: " + string.Join(", ", numbers));

        // Clear
        numbers.Clear();

        Console.WriteLine("Count: " + numbers.Count);
    }
}*/
/*using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using ConsoleApp1.Exercises;

class Program
{
   
        /*SortedDictionary<int, string> employees =
            new SortedDictionary<int, string>();

        // 1. Add elements in random order
        employees.Add(104, "Sneha");
        employees.Add(102, "Priya");
        employees.Add(105, "Kiran");
        employees.Add(101, "Rahul");
        employees.Add(103, "Arjun");

        // 2. Display all elements
        foreach (var emp in employees)
        {
            Console.WriteLine($"{emp.Key} - {emp.Value}");
        }

        // 3. Access by key
        Console.WriteLine("Employee: " + employees[102]);

        // 4. Update a value
        employees[102] = "Anjali";

        // 5. Remove an element
        employees.Remove(103);

        // 6. Search by key
        Console.WriteLine("Key exists: " + employees.ContainsKey(101));

        // 7. Search by value
        Console.WriteLine("Value exists: " + employees.ContainsValue("Rahul"));

        // 8. Safely retrieve an element
        if (employees.TryGetValue(104, out string? name))
        {
            Console.WriteLine("Found: " + name);
        }

        // 9. Count elements
        Console.WriteLine("Count: " + employees.Count);

        // 10. Display updated collection
        Console.WriteLine("Updated collection:");

        foreach (var emp in employees)
        {
            Console.WriteLine($"{emp.Key} - {emp.Value}");
        }

        // 11. Clear collection
        employees.Clear();
        Exercise_1 exercise = new Exercise_1();
        exercise.AddProduct(new Product { Id = 106, Name = "Headphones", Price = 2000, Quantity = 5 });
        exercise.SearchProduct(106);
        exercise.UpdateQuantity(106, 10);
        exercise.RemoveProduct(106);
        exercise.MostExpensiveProduct();
        exercise.LowStockProducts();
        exercise.TotalInventoryValue();
        // Exercise 1 - Product Management
        Exercise_1 exercise1 = new Exercise_1();
        exercise1.AddProduct(new Product { Id = 106, Name = "Headphones", Price = 2000, Quantity = 5 });
        exercise1.SearchProduct(106);
        exercise1.UpdateQuantity(106, 10);
        exercise1.RemoveProduct(106);
        exercise1.MostExpensiveProduct();
        exercise1.LowStockProducts();
        exercise1.TotalInventoryValue();
        // Exercise 2 - Employee Management
        Exercise_2 exercise2 = new Exercise_2();

        exercise2.AddDepartment("Testing");

        exercise2.AddEmployee("IT", new Employee
        {
            Id = 8,
            Name = "David",
            Designation = "Developer"
        });

        exercise2.SearchEmployee(8);
        exercise2.TransferEmployee(2);
        exercise2.DisplayEmployeeCount();
        exercise2.HighestEmployeeDepartment();
        exercise2.TotalEmployees();


        // Exercise 3 - Technical Support System
        Exercise_3 exercise3 = new Exercise_3();

        exercise3.AddTicket(new Ticket
        {
            TicketId = 106,
            Description = "System error",
            Status = "Pending"
        });

        exercise3.ProcessTicket();
        exercise3.ProcessTicket();
        exercise3.DisplayPendingTickets();
        exercise3.DisplayLatestResolvedTicket();
        exercise3.ReopenTicket();
        exercise3.DisplayTicketCounts();


        // Exercise 4 - Training Registration System
        Exercise_4 exercise4 = new Exercise_4();

        exercise4.RegisterParticipant("C#", "David");
        exercise4.RegisterParticipant("C#", "Rahul");
        exercise4.RemoveParticipant("SQL", "Kiran");
        exercise4.DisplayUniqueParticipants();
        exercise4.CommonParticipants();
        exercise4.AllCoursesParticipants();
        exercise4.DisplayCourseCount();
        exercise4.TotalUniqueParticipants();
        public delegate int Operation(int a, int b);
    public static int Add(int a,int b)
    {
        return a + b;
    }
    public static int Subtract(int a, int b)
    {
        return a - b;
    }
    public static int Multiply(int a, int b)
    {
        return a * b;
    }
    public static int Divide(int a, int b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Cannot divide by zero");
        }
        return a / b;
    }
    public static void Main(string[] args)
    {
        Operation op = Add;
        Console.WriteLine(op(10,30));
        op = Subtract;
        Console.WriteLine(op(10, 30));
    }



} */
/*using System;

class Program
{
 public delegate double DeliveryCharge(double distance);

 public static double StandardDelivery(double distance)
 {
     return distance * 10;
 }

 public static double ExpressDelivery(double distance)
 {
     return distance * 20;
 }

 public static void ProcessDelivery(double distance, DeliveryCharge calculate)
 {
     double charge = calculate(distance);

     Console.WriteLine("Delivery charge: " + charge);
 }

 public static void Main(string[] args)
 {
     ProcessDelivery(15, StandardDelivery);

     ProcessDelivery(15, ExpressDelivery);
 }
}*/

//delegate example with events
/*using System;

class OrderService
{
    public delegate void OrderHandler(string orderId);

    public event OrderHandler? OrderPlaced;

    public void PlaceOrder(string orderId)
    {
        Console.WriteLine("Order placed: " + orderId);

        OrderPlaced?.Invoke(orderId);
    }
}

class Program
{
    public static void SendEmail(string orderId)
    {
        Console.WriteLine("Email sent for: " + orderId);
    }

    public static void SendSMS(string orderId)
    {
        Console.WriteLine("SMS sent for: " + orderId);
    }

    public static void NotifyWarehouse(string orderId)
    {
        Console.WriteLine("Warehouse notified: " + orderId);
    }

    public static void Main(string[] args)
    {
        OrderService service = new OrderService();

        // Subscribe to the event
        service.OrderPlaced += SendEmail;
        service.OrderPlaced += SendSMS;
        service.OrderPlaced += NotifyWarehouse;

        service.PlaceOrder("ORD101");

        // Unsubscribe from the event
        service.OrderPlaced -= SendSMS;

        Console.WriteLine();

        service.PlaceOrder("ORD102");
    }
}*/
/*using System;

class Program
{
    public delegate int Operation(int a, int b);

    public static void Main(string[] args)
    {
        Operation add = (a, b) => a + b; // Lambda Expression

        Operation subtract = (a, b) => a - b;

        Operation multiply = (a, b) => a * b;
        Operation calculate = (a, b) =>
        {
            int re = a + b;
            Console.WriteLine("Calculating sum: ");
            return re;
        };
        Console.WriteLine("Sum: " + calculate(20, 10));

        Console.WriteLine("Addition: " + add(20, 10));

        Console.WriteLine("Subtraction: " + subtract(20, 10));

        Console.WriteLine("Multiplication: " + multiply(20, 10));
    }
}*/
using System;
using System.Collections.Generic;

class Program
{
    public static void Main(string[] args)
    {
        List<int> numbers = new List<int>()
        {
            10, 15, 20, 25, 30, 35, 40
        };

        // Find the first number greater than 25
        int result = numbers.Find(n => n > 25);

        Console.WriteLine("First match: " + result);

        // Find all even numbers
        List<int> even = numbers.FindAll(n => n % 2 == 0);

        Console.WriteLine("Even numbers: " + string.Join(", ", even));

        // Check whether any number is greater than 35
        bool exists = numbers.Exists(n => n > 35);

        Console.WriteLine("Exists: " + exists);

        // Remove all numbers below 25
        numbers.RemoveAll(n => n < 25);

        Console.WriteLine("Remaining: " + string.Join(", ", numbers));
    }
}
//linq(Language Integrated Query) - query syntax and method syntax