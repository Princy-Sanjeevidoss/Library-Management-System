using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    public static class LibraryDatabase
    {
        private const string StorageFolderName = "DataStore";
        private static readonly string StoragePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, StorageFolderName);

        // Stores all books
        public static List<Book> Books { get; private set; }

        // Stores all users (Admin + User)
        public static List<User> Users { get; private set; }

        // Stores borrowing history
        public static List<BorrowRecord> BorrowRecords { get; private set; }

        // Stores users waiting for books
        public static List<Waitlist> Waitlists { get; private set; }

        // Stores currently logged in user session
        public static User CurrentUser { get; set; }

        // Static constructor to seed initial data
        static LibraryDatabase()
        {
            EnsureStorageFolder();

            Books = LoadList<Book>("books.xml");
            Users = LoadList<User>("users.xml");
            BorrowRecords = LoadList<BorrowRecord>("borrowrecords.xml");
            Waitlists = LoadList<Waitlist>("waitlists.xml");

            if (Books.Count == 0)
            {
                SeedBooks();
            }

            if (Users.Count == 0)
            {
                SeedUsers();
            }

            SaveAll();
        }

        private static void SeedBooks()
        {
            Books = new List<Book>();

            Book book1 = new Book();
            book1.BookId = 101;
            book1.Title = "The C# Programming Yellow Book";
            book1.Author = "Rob Miles";
            book1.Category = "Programming";
            book1.Priority = "High";
            book1.IsAvailable = true;
            Books.Add(book1);

            Book book2 = new Book();
            book2.BookId = 102;
            book2.Title = "Clean Code";
            book2.Author = "Robert C. Martin";
            book2.Category = "Programming";
            book2.Priority = "High";
            book2.IsAvailable = true;
            Books.Add(book2);

            Book book3 = new Book();
            book3.BookId = 103;
            book3.Title = "The Hobbit";
            book3.Author = "J.R.R. Tolkien";
            book3.Category = "Fiction";
            book3.Priority = "Medium";
            book3.IsAvailable = true;
            Books.Add(book3);

            SaveBooks();
        }

        private static void SeedUsers()
        {
            Users = new List<User>();

            User admin = new User();
            admin.UserId = 1;
            admin.Name = "System Admin";
            admin.Email = "admin@library.com";
            admin.Password = "admin";
            admin.Role = "Admin";
            Users.Add(admin);

            User user = new User();
            user.UserId = 2;
            user.Name = "John Doe";
            user.Email = "john@user.com";
            user.Password = "user";
            user.Role = "User";
            Users.Add(user);

            SaveUsers();
        }

        private static void EnsureStorageFolder()
        {
            if (!Directory.Exists(StoragePath))
            {
                Directory.CreateDirectory(StoragePath);
            }
        }

        private static List<T> LoadList<T>(string fileName)
        {
            string fullPath = Path.Combine(StoragePath, fileName);
            if (!File.Exists(fullPath))
            {
                return new List<T>();
            }

            try
            {
                var serializer = new XmlSerializer(typeof(List<T>));
                using (var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                {
                    return (List<T>)serializer.Deserialize(stream) ?? new List<T>();
                }
            }
            catch (Exception)
            {
                return new List<T>();
            }
        }

        private static void SaveList<T>(string fileName, List<T> items)
        {
            string fullPath = Path.Combine(StoragePath, fileName);
            try
            {
                var serializer = new XmlSerializer(typeof(List<T>));
                using (var stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
                {
                    serializer.Serialize(stream, items);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("[Data] Failed to save " + fileName + ": " + ex.Message);
            }
        }

        public static void SaveAll()
        {
            SaveBooks();
            SaveUsers();
            SaveBorrowRecords();
            SaveWaitlists();
        }

        public static void SaveBooks()
        {
            SaveList("books.xml", Books ?? new List<Book>());
        }

        public static void SaveUsers()
        {
            SaveList("users.xml", Users ?? new List<User>());
        }

        public static void SaveBorrowRecords()
        {
            SaveList("borrowrecords.xml", BorrowRecords ?? new List<BorrowRecord>());
        }

        public static void SaveWaitlists()
        {
            SaveList("waitlists.xml", Waitlists ?? new List<Waitlist>());
        }
    }
}
