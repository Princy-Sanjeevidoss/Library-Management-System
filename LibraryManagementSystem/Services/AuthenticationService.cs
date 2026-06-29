using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Utilities;


namespace LibraryManagementSystem.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        public void Register()
        {
            ConsoleHelper.Clear();
            Console.WriteLine("===== User Registration =====");

            User user = new User();

            Console.Write("Enter User ID : ");
            user.UserId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Name : ");
            user.Name = Console.ReadLine();

            Console.Write("Enter Email : ");
            user.Email = Console.ReadLine();

            Console.Write("Enter Password : ");
            user.Password = Console.ReadLine();

            Console.Write("Enter Role (Admin/User) : ");
            user.Role = Console.ReadLine();

            // Check duplicate email
            bool exists = LibraryDatabase.Users.Any
            (
                u => u.Email.Equals(user.Email,
                StringComparison.OrdinalIgnoreCase)
            );

            if (exists)
            {
                Console.WriteLine("Email already registered.");
                return;
            }

            LibraryDatabase.Users.Add(user);
            LibraryDatabase.SaveUsers();

            Console.WriteLine("Registration Successful!");
            Console.WriteLine("Your account has been stored in the local library database.");
            Console.WriteLine("Saved user data to: " + System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "DataStore", "users.xml"));
        }

        public void Login()
        {
            ConsoleHelper.Clear();
            Console.WriteLine("===== Login =====");

            Console.Write("Email : ");
            string email = Console.ReadLine();

            Console.Write("Password : ");
            string password = Console.ReadLine();

            User user = LibraryDatabase.Users.FirstOrDefault
            (
                u => u.Email == email &&
                     u.Password == password
            );

            if (user == null)
            {
                LibraryDatabase.CurrentUser = null;
                Console.WriteLine("Invalid Email or Password.");
                return;
            }

            LibraryDatabase.CurrentUser = user;
            Console.WriteLine();
            Console.WriteLine("Welcome " + user.Name);
            Console.WriteLine("Role : " + user.Role);

            if (user.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Opening Admin Menu...");
            }
            else
            {
                Console.WriteLine("Opening User Menu...");
            }
        }
    }
}
