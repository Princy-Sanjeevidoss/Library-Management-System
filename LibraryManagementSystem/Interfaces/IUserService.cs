using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Interfaces
{
    public interface IUserService
    {
        void ViewUsers();
        void DeleteUser();
        void UpdateUser();
    }
}
