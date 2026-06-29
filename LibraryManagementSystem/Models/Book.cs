    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace LibraryManagementSystem.Models
    {
        public class Book
        {
            // Unique ID for the book
            public int BookId { get; set; }

            // Name of the book
            public string Title { get; set; }

            // Author name
            public string Author { get; set; }

            // Category (Programming, Fiction, History, etc.)
            public string Category { get; set; }

            // Priority (High, Medium, Low)
            public string Priority { get; set; }

            // True = Available, False = Borrowed
            public bool IsAvailable { get; set; }

            // Constructor
            public Book()
            {
                IsAvailable = true;
            }
        }
    }
