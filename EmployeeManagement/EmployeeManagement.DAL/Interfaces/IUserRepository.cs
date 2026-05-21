using EmployeeManagement.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EmployeeManagement.DAL.Interfaces
{
    public interface IUserRepository  
    {
        int Insert(UserDTO user);
        Task<UserDTO?> GetByEmailAsync(string email);
    }
}
