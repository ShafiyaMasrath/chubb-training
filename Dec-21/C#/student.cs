using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class student
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public int Marks1 { get; set; }
        public int Marks2 { get; set; }
        public int Marks3 { get; set; }
        public void CalculateTotal()
        {
            int total = Marks1 + Marks2 + Marks3;
            Console.WriteLine($"Total Marks: {total}");
        }

        public void CalculateAverage()
        {
            double average = (Marks1 + Marks2 + Marks3) / 3.0;
            Console.WriteLine($"Average Marks: {average}");
        }
        public void DisplayStudentDetails()
        {
            Console.WriteLine($"Student ID: {StudentId}");
            Console.WriteLine($"Student Name: {Name}");
            Console.WriteLine($"Marks 1: {Marks1}");
            Console.WriteLine($"Marks 2: {Marks2}");
            Console.WriteLine($"Marks 3: {Marks3}");
        }
    }
}
