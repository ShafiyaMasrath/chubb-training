using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public bool IsAvailable { get; set; }
        public void BorrowBook()
        {
            if (IsAvailable)
            {
                IsAvailable = false;
                Console.WriteLine($"Book '{Title}' has been borrowed.");
            }
            else
            {
                Console.WriteLine($"Book '{Title}' is currently not available.");
            }
        }
        public void ReturnBook()
        {
            IsAvailable = true;
            Console.WriteLine($"Book '{Title}' has been returned.");
        }
        public void DisplayBookDetails()
        {
            Console.WriteLine($"Book ID: {BookId}");
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Author: {Author}");
            Console.WriteLine($"Availability: {(IsAvailable ? "Available" : "Not Available")}");
        }
    }
}
