using System;

namespace ConsoleApp1.Exercises
{
    delegate double DeliveryCharge(double distance);

    internal class Exercise2
    {
        double Standard(double distance)
        {
            return distance * 10;
        }

        double Express(double distance)
        {
            return distance * 20;
        }

        double Premium(double distance)
        {
            return distance * 30;
        }

        void CalculateDelivery(double distance, DeliveryCharge charge)
        {
            Console.WriteLine("Delivery Charge: " + charge(distance));
        }

        public void Run()
        {
            double distance = 25;

            Console.WriteLine("Standard Delivery:");

            DeliveryCharge standard = Standard;
            CalculateDelivery(distance, standard);

            Console.WriteLine("Express Delivery:");

            DeliveryCharge express = Express;
            CalculateDelivery(distance, express);

            Console.WriteLine("Premium Delivery:");

            DeliveryCharge premium = Premium;
            CalculateDelivery(distance, premium);

            Console.WriteLine("\nUsing Lambda Expressions:");

            CalculateDelivery(25, d => d * 10);
            CalculateDelivery(25, d => d * 20);
            CalculateDelivery(25, d => d * 30);
        }
    }
}