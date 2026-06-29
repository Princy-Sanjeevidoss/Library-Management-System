using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Utilities;

namespace LibraryManagementSystem.Services
{
    public class BorrowService : IBorrowService
    {
        private readonly IEmailService _emailService;

        public BorrowService()
        {
            _emailService = new EmailService();
        }

        public void BorrowBook()
        {
            ConsoleHelper.Clear();
            Console.WriteLine("===== Borrow Book =====");

            if (LibraryDatabase.CurrentUser == null)
            {
                Console.WriteLine("No user logged in.");
                return;
            }

            Console.Write("Enter Book ID to Borrow: ");
            int bookId;
            if (!int.TryParse(Console.ReadLine(), out bookId))
            {
                Console.WriteLine("Invalid Book ID format.");
                return;
            }

            Book book = LibraryDatabase.Books.FirstOrDefault(b => b.BookId == bookId);
            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }

            if (!book.IsAvailable)
            {
                Console.WriteLine("This book is currently borrowed.");
                Console.Write("Would you like to join the waitlist for this book? (yes/no): ");
                string choice = Console.ReadLine();

                if (choice != null && choice.Equals("yes", StringComparison.OrdinalIgnoreCase))
                {
                    bool alreadyWaitlisted = LibraryDatabase.Waitlists.Any(w => w.BookId == book.BookId && w.UserId == LibraryDatabase.CurrentUser.UserId);
                    if (alreadyWaitlisted)
                    {
                        Console.WriteLine("You are already on the waitlist for this book.");
                        return;
                    }

                    Waitlist waitlist = new Waitlist();
                    waitlist.WaitlistId = LibraryDatabase.Waitlists.Count + 1;
                    waitlist.BookId = book.BookId;
                    waitlist.UserId = LibraryDatabase.CurrentUser.UserId;
                    waitlist.Email = LibraryDatabase.CurrentUser.Email;
                    waitlist.JoinedDate = DateTime.Now;

                    LibraryDatabase.Waitlists.Add(waitlist);
                    LibraryDatabase.SaveWaitlists();
                    Console.WriteLine("You have been added to the waitlist for this book.");

                    string subject = "Waitlist Confirmation: " + book.Title;
                    string body = "Hello " + LibraryDatabase.CurrentUser.Name + ",\n\n" +
                                  "You have successfully joined the waitlist for the book '" + book.Title + "' (ID: " + book.BookId + ") by " + book.Author + ".\n" +
                                  "We will send you another email as soon as the book becomes available.\n\n" +
                                  "Best regards,\n" +
                                  "Library Management System";
                    _emailService.SendEmail(waitlist.Email, subject, body);
                }
                else
                {
                    Console.WriteLine("Borrowing cancelled.");
                }
                return;
            }

            // Borrow the book
            book.IsAvailable = false;

            BorrowRecord record = new BorrowRecord();
            record.BorrowId = LibraryDatabase.BorrowRecords.Count + 1;
            record.BookId = book.BookId;
            record.UserId = LibraryDatabase.CurrentUser.UserId;
            record.BorrowDate = DateTime.Now;
            record.DueDate = DateTime.Now.AddDays(14);
            record.ReturnDate = null;

            LibraryDatabase.BorrowRecords.Add(record);
            LibraryDatabase.SaveAll();

            Console.WriteLine("Book borrowed successfully!");
            Console.WriteLine("Due Date: " + record.DueDate.ToShortDateString());
        }

        public void ReturnBook()
        {
            ConsoleHelper.Clear();
            Console.WriteLine("===== Return Book =====");

            if (LibraryDatabase.CurrentUser == null)
            {
                Console.WriteLine("No user logged in.");
                return;
            }

            Console.Write("Enter Book ID to Return: ");
            int bookId;
            if (!int.TryParse(Console.ReadLine(), out bookId))
            {
                Console.WriteLine("Invalid Book ID format.");
                return;
            }

            Book book = LibraryDatabase.Books.FirstOrDefault(b => b.BookId == bookId);
            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }

            BorrowRecord record = LibraryDatabase.BorrowRecords.FirstOrDefault(
                r => r.BookId == bookId && 
                     r.UserId == LibraryDatabase.CurrentUser.UserId && 
                     r.ReturnDate == null
            );

            if (record == null)
            {
                Console.WriteLine("No active borrowing record found for this book and current user.");
                return;
            }

            // Return the book
            record.ReturnDate = DateTime.Now;
            book.IsAvailable = true;

            Console.WriteLine("Book returned successfully!");

            // Check waitlist
            var nextOnWaitlist = LibraryDatabase.Waitlists
                .Where(w => w.BookId == bookId)
                .OrderBy(w => w.JoinedDate)
                .FirstOrDefault();

            if (nextOnWaitlist != null)
            {
                Console.WriteLine();
                Console.WriteLine("NOTIFICATION: The book '" + book.Title + "' is now available.");
                Console.WriteLine("First user on waitlist: " + nextOnWaitlist.Email);

                var user = LibraryDatabase.Users.FirstOrDefault(u => u.UserId == nextOnWaitlist.UserId);
                string userName = user != null ? user.Name : "User";

                string subject = "Book Available: " + book.Title;
                string body = "Hello " + userName + ",\n\n" +
                              "Good news! The book '" + book.Title + "' (ID: " + book.BookId + ") by " + book.Author + " that you joined the waitlist for is now available for borrowing.\n\n" +
                              "Please log in to borrow it at your earliest convenience.\n\n" +
                              "Best regards,\n" +
                              "Library Management System";

                _emailService.SendEmail(nextOnWaitlist.Email, subject, body);
                
                // Remove the user from the waitlist since they are notified
                LibraryDatabase.Waitlists.Remove(nextOnWaitlist);
                LibraryDatabase.SaveAll();
            }
        }

        public void ViewBorrowHistory()
        {
            ConsoleHelper.Clear();
            Console.WriteLine("===== BORROW HISTORY =====");

            if (LibraryDatabase.CurrentUser == null)
            {
                Console.WriteLine("No user logged in.");
                return;
            }

            bool isAdmin = LibraryDatabase.CurrentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
            List<BorrowRecord> records;

            if (isAdmin)
            {
                records = LibraryDatabase.BorrowRecords;
            }
            else
            {
                records = LibraryDatabase.BorrowRecords
                    .Where(r => r.UserId == LibraryDatabase.CurrentUser.UserId)
                    .ToList();
            }

            if (records.Count == 0)
            {
                Console.WriteLine("No borrowing records found.");
                return;
            }

            foreach (var record in records)
            {
                Book book = LibraryDatabase.Books.FirstOrDefault(b => b.BookId == record.BookId);
                User user = LibraryDatabase.Users.FirstOrDefault(u => u.UserId == record.UserId);

                string bookTitle = book != null ? book.Title : "Unknown Book (ID: " + record.BookId + ")";
                string userName = user != null ? user.Name : "Unknown User (ID: " + record.UserId + ")";

                Console.WriteLine("--------------------------------");
                Console.WriteLine("Record ID   : " + record.BorrowId);
                Console.WriteLine("Book Title  : " + bookTitle);
                if (isAdmin)
                {
                    Console.WriteLine("User        : " + userName);
                }
                Console.WriteLine("Borrow Date : " + record.BorrowDate.ToShortDateString());
                Console.WriteLine("Due Date    : " + record.DueDate.ToShortDateString());
                Console.WriteLine("Status      : " + (record.ReturnDate.HasValue ? "Returned on " + record.ReturnDate.Value.ToShortDateString() : "Borrowed"));
                Console.WriteLine("--------------------------------");
            }
        }
    }
}
