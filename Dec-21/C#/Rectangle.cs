using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class Rectangle
    {
        public double Length { get; set; }
        public double Width { get; set; }

        public void CalculateArea()
        {
            Console.WriteLine($"Area: {Length * Width}");

        }

        public void CalculatePerimeter()
        {
            Console.WriteLine($"Perimeter: {2 * (Length + Width)}");

        }
    }
        
}
