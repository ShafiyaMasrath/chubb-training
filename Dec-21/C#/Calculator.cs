using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class Calculator

    {
        public int a{ get; set; }
        public int b { get; set; }
        public void add()
        {
            int sum = a + b;
            Console.WriteLine($"Sum: {sum}");
        }
        public void subtract()
        {
            int difference = a - b;
            Console.WriteLine($"Difference: {difference}");
        }
        public void multiply()
        {
            int product = a * b;
            Console.WriteLine($"Product: {product}");
        }
        public void divide()
        {
            if (b != 0)
            {
                double quotient = (double)a / b;
                Console.WriteLine($"Quotient: {quotient}");
            }
            else
            {
                Console.WriteLine("Error: Division by zero is not allowed.");
            }
        }
    }
}
