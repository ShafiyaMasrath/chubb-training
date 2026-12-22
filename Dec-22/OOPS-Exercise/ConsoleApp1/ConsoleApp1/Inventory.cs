using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Inventory
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        private int availableQuantity=60;
        public int AvailableQuantity
        {
            get { return availableQuantity; }
        }
        public void AddItem(int quantity)
        {
            if(quantity <= 0)
            {
                Console.WriteLine("Invalid quantity. Please enter a positive value.");
                return;
            }
            availableQuantity += quantity;
            Console.WriteLine("Item added successfully. New available quantity: " + availableQuantity);
        }
        public void RemoveItem(int quantity)
        {
            if (quantity <= availableQuantity)
            {
                availableQuantity -= quantity;
                Console.WriteLine("Item removed successfully. New available quantity: " + availableQuantity);
            }
            else
            {
                Console.WriteLine("Insufficient quantity available. Available quantity: " + availableQuantity);
            }
        }
        public void DisplayItemDetails()
        {
            Console.WriteLine("Item ID: " + ItemId);
            Console.WriteLine("Item Name: " + ItemName);
            Console.WriteLine("Available Quantity: " + availableQuantity);
        }
    }
}
