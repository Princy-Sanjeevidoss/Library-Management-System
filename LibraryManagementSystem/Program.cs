using System;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.Utilities;

namespace LibraryManagementSystem
{
    class Program
    {
        private static readonly IAuthenticationService AuthService = new AuthenticationService();
        private static readonly IBookService BookService = new BookService();
        private static readonly IUserService UserService = new UserService();
        private static readonly IBorrowService BorrowService = new BorrowService();

        static void Main(string[] args)
        {
            while (true)
            {
                ConsoleHelper.Clear();
                Console.WriteLine("=============================================");
                Console.WriteLine("    WELCOME TO LIBRARY MANAGEMENT SYSTEM     ");
                Console.WriteLine("=============================================");
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Register");
                Console.WriteLine("3. Exit");
                Console.WriteLine("=============================================");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AuthService.Login();
                        Console.WriteLine("\nPress any key to continue...");
                        ConsoleHelper.ReadKey();
                        if (LibraryDatabase.CurrentUser != null)
                        {
                            RunSessionMenu();
                        }
                        break;
                    case "2":
                        AuthService.Register();
                        Console.WriteLine("\nPress any key to continue...");
                        ConsoleHelper.ReadKey();
                        break;
                    case "3":
                        Console.WriteLine("\nThank you for using Library Management System. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("\nInvalid option. Press any key to try again.");
                        ConsoleHelper.ReadKey();
                        break;
                }
            }
        }

        private static void RunSessionMenu()
        {
            bool loggedIn = true;
            while (loggedIn && LibraryDatabase.CurrentUser != null)
            {
                bool isAdmin = LibraryDatabase.CurrentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
                if (isAdmin)
                {
                    loggedIn = ShowAdminMenu();
                }
                else
                {
                    loggedIn = ShowUserMenu();
                }
            }
        }

        private static bool ShowAdminMenu()
        {
            ConsoleHelper.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("                ADMIN MENU                   ");
            Console.WriteLine("=============================================");
            Console.WriteLine("Logged in as: " + LibraryDatabase.CurrentUser.Name + " (Admin)");
            Console.WriteLine("=============================================");
            Console.WriteLine("1. Add Book");
            Console.WriteLine("2. Update Book");
            Console.WriteLine("3. Delete Book");
            Console.WriteLine("4. View All Books");
            Console.WriteLine("5. Search Book by Title");
            Console.WriteLine("6. Filter Books (Available/Borrowed)");
            Console.WriteLine("7. View All Users");
            Console.WriteLine("8. Update User");
            Console.WriteLine("9. Delete User");
            Console.WriteLine("10. View Borrow History");
            Console.WriteLine("11. Logout");
            Console.WriteLine("=============================================");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    BookService.AddBook();
                    break;
                case "2":
                    BookService.UpdateBook();
                    break;
                case "3":
                    BookService.DeleteBook();
                    break;
                case "4":
                    BookService.ViewBooks();
                    break;
                case "5":
                    BookService.SearchBook();
                    break;
                case "6":
                    BookService.FilterBooks();
                    break;
                case "7":
                    UserService.ViewUsers();
                    break;
                case "8":
                    UserService.UpdateUser();
                    break;
                case "9":
                    UserService.DeleteUser();
                    break;
                case "10":
                    BorrowService.ViewBorrowHistory();
                    break;
                case "11":
                    LibraryDatabase.CurrentUser = null;
                    Console.WriteLine("\nLogged out successfully.");
                    return false;
                default:
                    Console.WriteLine("\nInvalid option.");
                    break;
            }
            Console.WriteLine("\nPress any key to return to menu...");
            ConsoleHelper.ReadKey();
            return true;
        }

        private static bool ShowUserMenu()
        {
            ConsoleHelper.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("                USER MENU                    ");
            Console.WriteLine("=============================================");
            Console.WriteLine("Logged in as: " + LibraryDatabase.CurrentUser.Name);
            Console.WriteLine("=============================================");
            Console.WriteLine("1. View All Books");
            Console.WriteLine("2. Search Book by Title");
            Console.WriteLine("3. Filter Books (Available/Borrowed)");
            Console.WriteLine("4. Borrow a Book");
            Console.WriteLine("5. Return a Book");
            Console.WriteLine("6. View My Borrow History");
            Console.WriteLine("7. Logout");
            Console.WriteLine("=============================================");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    BookService.ViewBooks();
                    break;
                case "2":
                    BookService.SearchBook();
                    break;
                case "3":
                    BookService.FilterBooks();
                    break;
                case "4":
                    BorrowService.BorrowBook();
                    break;
                case "5":
                    BorrowService.ReturnBook();
                    break;
                case "6":
                    BorrowService.ViewBorrowHistory();
                    break;
                case "7":
                    LibraryDatabase.CurrentUser = null;
                    Console.WriteLine("\nLogged out successfully.");
                    return false;
                default:
                    Console.WriteLine("\nInvalid option.");
                    break;
            }
            Console.WriteLine("\nPress any key to return to menu...");
            ConsoleHelper.ReadKey();
            return true;
        }
    }
}
