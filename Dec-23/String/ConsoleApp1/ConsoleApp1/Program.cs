/*using System;

public static class NumberExtensions
{
    public static bool IsEven(this int number)
    {
        return number % 2 == 0;
    }

    public static int Square(this int number)
    {
        return number * number;
    }

    public static bool IsPositive(this int number)
    {
        return number > 0;
    }
}

class Program
{
    public static void Main(string[] args)
    {
        int number = 10;

        Console.WriteLine("Even: " + number.IsEven());

        Console.WriteLine("Square: " + number.Square());

        Console.WriteLine("Positive: " + number.IsPositive());
    }
}*/
using System;

class Program
{
    public static void Main(string[] args)
    {
        object[] values = { 100, "Rahul", 65.4, true };
        foreach(object value in values)
        {
            switch (value)
            {
                case int i:
                    Console.WriteLine($"Integer: {i}");
                    break;
                case string s:
                    Console.WriteLine($"String: {s}");
                    break;
                case double d:
                    Console.WriteLine($"Double: {d}");
                    break;
                case bool b:
                    Console.WriteLine($"Boolean: {b}");
                    break;
                default:
                    Console.WriteLine("Unknown type");
                    break;
            }
        }
    }
}