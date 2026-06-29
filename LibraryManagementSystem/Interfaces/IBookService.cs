using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Interfaces
{
    public interface IBookService
    {
        void AddBook();

        void UpdateBook();

        void DeleteBook();

        void ViewBooks();

        void SearchBook();

        void FilterBooks();
    }
}
