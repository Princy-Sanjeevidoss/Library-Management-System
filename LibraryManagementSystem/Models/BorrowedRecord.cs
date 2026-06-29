using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Models
{
    public class BorrowRecord
    {
        // Unique Borrow Transaction ID
        public int BorrowId { get; set; }

        // Book Borrowed
        public int BookId { get; set; }

        // User who borrowed
        public int UserId { get; set; }

        // Borrow Date
        public DateTime BorrowDate { get; set; }

        // Due Date
        public DateTime DueDate { get; set; }

        // Return Date (Nullable because book may not be returned yet)
        public DateTime? ReturnDate { get; set; }

        // Constructor
        public BorrowRecord()
        {
            BorrowDate = DateTime.Now;

            // Due Date = 14 days from borrow date
            DueDate = BorrowDate.AddDays(14);

            ReturnDate = null;
        }
    }
}
