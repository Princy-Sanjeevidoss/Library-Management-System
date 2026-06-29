using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Models
{

    public class Admin : User
    {
        // Additional property for Admin
        public string AdminCode { get; set; }

        // Constructor
        public Admin()
        {
            Role = "Admin";
        }
    }
}
