using EmployeeManagement.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeManagement.Models;
using EmployeeManagement.Models.DTOs;
namespace EmployeeManagement.BLL.Interfaces
{
    public interface IEmployeeService
    {
        List<Employee> GetAll();
        void Insert(EmployeeDTO employee);
        bool Update(EmployeeUpdateDTO employeeDto);
        Task<Employee?> GetByEmailAsync(string Email);
        void Delete(int id);
    }
}


