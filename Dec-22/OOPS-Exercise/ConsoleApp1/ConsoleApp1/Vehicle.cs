using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public class Vehcile
    {
        public int VehicelNumber { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public virtual void start()
        {
            Console.WriteLine("Vehicle started");
        }
    }
    public class Car : Vehcile
    {
        public int NumberOfDoors { get; set; }
        public override void start()
        {
            Console.WriteLine("Car engine started");
        }
    }
    public class Bike : Vehcile
    {
        public int EngineCapacity { get; set; }
        public override void start()
        {
            Console.WriteLine("Bike engine started");
        }
    }
    public class Bus : Vehcile
    {
        public int SeatingCapacity { get; set; }
        public override void start()
        {
            Console.WriteLine("Bus engine started");
        }
    }
}

