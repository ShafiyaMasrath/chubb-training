using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Calculator
    {
        public int add(int x, int y)
        {
            return x + y;
        }
        public int add(int x, int y, int z)
        {
            return x + y + z;
        }
        public double add(double x, double y)
        {
            return x + y;
        }
        public int subtract(int x, int y)
        {
            return x - y;
        }
        public int subtract(int x, int y, int z)
        {
            return x - y - z;
        }
        public int multiply(int x, int y)
        {
            return x * y;
        }
        public int multiply(int x, int y, int z)
        {
            return x * y * z;
        }
        public int divide(int x, int y)
        {
            if (y == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero.");
            }
            return x / y;
        }
        public int divide(int x, int y, int z)
        {
            if (y == 0 || z == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero.");
            }
            return x / y / z;
        }
    }
}
