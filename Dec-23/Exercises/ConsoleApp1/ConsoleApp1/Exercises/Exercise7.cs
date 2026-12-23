using System;

namespace ConsoleApp1.Exercises
{
    class OrderProduct
    {
        public int Stock { get; set; } = 20;
    }

    class InsufficientStockException : Exception
    {
        public InsufficientStockException(string message) : base(message)
        {
        }
    }

    internal class Exercise7
    {
        public void Run()
        {
            OrderProduct product = new OrderProduct();

            Console.WriteLine("Available Stock: " + product.Stock);

            try
            {
                Console.WriteLine("Enter quantity to purchase:");

                int quantity = Convert.ToInt32(Console.ReadLine());

                if (quantity <= 0)
                {
                    throw new ArgumentException("Quantity must be greater than zero");
                }

                if (quantity > product.Stock)
                {
                    throw new InsufficientStockException("Insufficient stock available");
                }

                product.Stock -= quantity;

                Console.WriteLine("Order successful!");
                Console.WriteLine("Remaining Stock: " + product.Stock);
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input. Please enter a number.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InsufficientStockException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Order processing completed");
            }
        }
    }
}