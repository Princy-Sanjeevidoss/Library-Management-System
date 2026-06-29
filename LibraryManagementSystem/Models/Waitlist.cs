using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Models
{
    public class Waitlist
    {
        // Unique Waitlist ID
        public int WaitlistId { get; set; }

        // Book ID
        public int BookId { get; set; }

        // User ID
        public int UserId { get; set; }

        // Email of the waiting user
        public string Email { get; set; }

        // Date when the user joined the waitlist
        public DateTime JoinedDate { get; set; }

        // Constructor
        public Waitlist()
        {
            JoinedDate = DateTime.Now;
        }
    }

}
