using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Library
    {
        private int availableBooks = 50;
        public int AvailableBook
        {
            get
            {
                return availableBooks;
            }
        }
        public void AddBook(int count)
        {
            if (count < 0)
            {
                Console.WriteLine("Invalid quantity.");
            }
            else
            {
                availableBooks += count;
            }
        }
        public void BorrowBook(int count)
        {
            if (count > 0 && count <= availableBooks)
            {
                availableBooks -= count;
            }
            else
            {
                Console.WriteLine("Invalid quantity."); 
            }
        }
    }
}
