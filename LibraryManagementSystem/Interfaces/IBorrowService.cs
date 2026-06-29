using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Interfaces
{
    public interface IBorrowService
    {
        void BorrowBook();
        void ReturnBook();
        void ViewBorrowHistory();
    }
}
