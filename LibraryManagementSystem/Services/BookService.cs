using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Utilities;

namespace LibraryManagementSystem.Services
{
    public class BookService : IBookService
    {
        public void AddBook()
        {
            ConsoleHelper.Clear();
            Console.WriteLine("===== Add Book =====");

            Book book = new Book();

            Console.Write("Book ID: ");
            book.BookId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Title: ");
            book.Title = Console.ReadLine();

            Console.Write("Author: ");
            book.Author = Console.ReadLine();

            Console.Write("Category: ");
            book.Category = Console.ReadLine();

            Console.Write("Priority (High/Medium/Low): ");
            book.Priority = Console.ReadLine();

            book.IsAvailable = true;

            LibraryDatabase.Books.Add(book);

            Console.WriteLine("Book Added Successfully.");
        }

        public void UpdateBook()
        {
            ConsoleHelper.Clear();
            Console.WriteLine("===== Update Book =====");

            Console.Write("Enter Book ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Book book = LibraryDatabase.Books.FirstOrDefault(b => b.BookId == id);

            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }

            Console.Write("New Title: ");
            book.Title = Console.ReadLine();

            Console.Write("New Author: ");
            book.Author = Console.ReadLine();

            Console.Write("New Category: ");
            book.Category = Console.ReadLine();

            Console.Write("New Priority: ");
            book.Priority = Console.ReadLine();

            Console.WriteLine("Book updated successfully.");
        }

        public void DeleteBook()
        {
            ConsoleHelper.Clear();
            Console.WriteLine("===== Delete Book =====");

            Console.Write("Enter Book ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Book book = LibraryDatabase.Books.FirstOrDefault(b => b.BookId == id);

            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }

            LibraryDatabase.Books.Remove(book);

            Console.WriteLine("Book deleted successfully.");
        }

        public void ViewBooks()
        {
            ConsoleHelper.Clear();
            Console.WriteLine("===== BOOK LIST =====");

            if (LibraryDatabase.Books.Count == 0)
            {
                Console.WriteLine("No books available.");
                return;
            }

            foreach (Book book in LibraryDatabase.Books)
            {
                Console.WriteLine("----------------------------");
                Console.WriteLine("Book ID : " + book.BookId);
                Console.WriteLine("Title   : " + book.Title);
                Console.WriteLine("Author  : " + book.Author);
                Console.WriteLine("Category: " + book.Category);
                Console.WriteLine("Priority: " + book.Priority);
                Console.WriteLine("Status  : " + (book.IsAvailable ? "Available" : "Borrowed"));
                Console.WriteLine("----------------------------");
            }
        }

        public void SearchBook()
        {
            ConsoleHelper.Clear();

            Console.Write("Enter Book Title: ");
            string title = Console.ReadLine();

            var books = LibraryDatabase.Books
                .Where(b => b.Title.ToLower().Contains(title.ToLower()))
                .ToList();

            if (books.Count == 0)
            {
                Console.WriteLine("Book Not Found.");
                return;
            }

            foreach (Book book in books)
            {
                Console.WriteLine("----------------------------");
                Console.WriteLine("Book ID : " + book.BookId);
                Console.WriteLine("Title   : " + book.Title);
                Console.WriteLine("Author  : " + book.Author);
                Console.WriteLine("Status  : " + (book.IsAvailable ? "Available" : "Borrowed"));
                Console.WriteLine("----------------------------");
            }
        }

        public void FilterBooks()
        {
            ConsoleHelper.Clear();
            Console.WriteLine("===== Filter Books =====");
            Console.WriteLine("1. Available Books");
            Console.WriteLine("2. Borrowed Books");

            Console.Write("Choose Option: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            List<Book> filteredBooks;

            if (choice == 1)
            {
                filteredBooks = LibraryDatabase.Books
                    .Where(b => b.IsAvailable)
                    .ToList();
            }
            else
            {
                filteredBooks = LibraryDatabase.Books
                    .Where(b => !b.IsAvailable)
                    .ToList();
            }

            if (filteredBooks.Count == 0)
            {
                Console.WriteLine("No books found.");
                return;
            }

            foreach (Book book in filteredBooks)
            {
                Console.WriteLine("--------------------------------");
                Console.WriteLine("Book ID : " + book.BookId);
                Console.WriteLine("Title   : " + book.Title);
                Console.WriteLine("Author  : " + book.Author);
                Console.WriteLine("Status  : " + (book.IsAvailable ? "Available" : "Borrowed"));
                Console.WriteLine("--------------------------------");
            }
        }
    }
}