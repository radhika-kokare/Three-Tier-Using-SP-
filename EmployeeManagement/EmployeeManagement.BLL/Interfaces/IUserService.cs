using EmployeeManagement.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EmployeeManagement.BLL.Interfaces
{
    public interface IUserService   
    {
        Task<int> CreateUser(UserDTO user);
    }
}