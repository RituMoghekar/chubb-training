using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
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
                Console.WriteLine(Title + " borrowed successfully.");
            }
            else
            {
                Console.WriteLine(Title + " is not available.");
            }
        }

        public void ReturnBook()
        {
            IsAvailable = true;
            Console.WriteLine(Title + " returned successfully.");
        }

        public void DisplayDetails()
        {
            Console.WriteLine("Book ID: " + BookId);
            Console.WriteLine("Title: " + Title);
            Console.WriteLine("Author: " + Author);
            Console.WriteLine("Available: " + IsAvailable);
        }
    }
}
