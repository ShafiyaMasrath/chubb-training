using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class Vehicle
    {
        public  int RegistrationNumber { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int speed { get; set; }
        public void Accelerate(int increment)
        {
            speed += increment;
            Console.WriteLine($"Vehicle accelerated. Current speed: {speed} km/h");
        }
        public void brake(int decrement)
        {
            speed -= decrement;
            if (speed < 0)
            {
                speed = 0;
            }
            Console.WriteLine($"Vehicle decelerated. Current speed: {speed} km/h");
        }
        public void DisplayVehicleDetails()
        {
            Console.WriteLine($"Registration Number: {RegistrationNumber}");
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Model: {Model}");
            Console.WriteLine($"Current Speed: {speed} km/h");
        }
    }
}
