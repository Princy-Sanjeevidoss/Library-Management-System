using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Models
{
    public class User
    {
        // Unique User ID
        public int UserId { get; set; }

        // User's Full Name
        public string Name { get; set; }

        // Email Address
        public string Email { get; set; }

        // Password
        public string Password { get; set; }

        // Role (Admin/User)
        public string Role { get; set; }

        // Default Constructor
        public User()
        {

        }
    }
}
