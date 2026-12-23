using System;

namespace ConsoleApp1.Exercises
{
    internal class TemperatureSensor
    {
        public int Temperature { get; set; }

        public event Action<int> TemperatureExceeded;

        public void UpdateTemperature(int temperature)
        {
            Temperature = temperature;

            Console.WriteLine("Temperature: " + Temperature);

            if (Temperature > 40)
            {
                TemperatureExceeded?.Invoke(Temperature);
            }
        }
    }

    internal class Exercise3
    {
        void SendAlert(int temperature)
        {
            Console.WriteLine("Alert! Temperature exceeded 40: " + temperature);
        }

        void LogTemperature(int temperature)
        {
            Console.WriteLine("Temperature logged: " + temperature);
        }

        public void Run()
        {
            TemperatureSensor sensor = new TemperatureSensor();

            sensor.TemperatureExceeded += SendAlert;
            sensor.TemperatureExceeded += LogTemperature;

            sensor.UpdateTemperature(30);
            sensor.UpdateTemperature(38);
            sensor.UpdateTemperature(42);
            sensor.UpdateTemperature(45);

            Console.WriteLine("\nUnsubscribing SendAlert:");

            sensor.TemperatureExceeded -= SendAlert;

            sensor.UpdateTemperature(50);
        }
    }
}