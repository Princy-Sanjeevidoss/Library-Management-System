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
    public class UserService : IUserService
    {
        public void ViewUsers()
        {
            ConsoleHelper.Clear();
            Console.WriteLine("===== USER LIST =====");

            if (LibraryDatabase.Users.Count == 0)
            {
                Console.WriteLine("No users found.");
                return;
            }

            foreach (User user in LibraryDatabase.Users)
            {
                Console.WriteLine("--------------------------------");
                Console.WriteLine("User ID : " + user.UserId);
                Console.WriteLine("Name    : " + user.Name);
                Console.WriteLine("Email   : " + user.Email);
                Console.WriteLine("Role    : " + user.Role);
                Console.WriteLine("--------------------------------");
            }
        }

        public void UpdateUser()
        {
            ConsoleHelper.Clear();
            Console.WriteLine("===== UPDATE USER =====");

            Console.Write("Enter User ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            User user = LibraryDatabase.Users.FirstOrDefault(u => u.UserId == id);

            if (user == null)
            {
                Console.WriteLine("User not found.");
                return;
            }

            Console.Write("New Name: ");
            user.Name = Console.ReadLine();

            Console.Write("New Email: ");
            user.Email = Console.ReadLine();

            Console.Write("New Role (Admin/User): ");
            user.Role = Console.ReadLine();

            Console.WriteLine("User updated successfully.");
        }

        public void DeleteUser()
        {
            ConsoleHelper.Clear();
            Console.WriteLine("===== DELETE USER =====");

            Console.Write("Enter User ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            User user = LibraryDatabase.Users.FirstOrDefault(u => u.UserId == id);

            if (user == null)
            {
                Console.WriteLine("User not found.");
                return;
            }

            LibraryDatabase.Users.Remove(user);

            Console.WriteLine("User deleted successfully.");
        }
    }
}
