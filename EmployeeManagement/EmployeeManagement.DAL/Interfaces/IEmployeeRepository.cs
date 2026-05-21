using EmployeeManagement.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeManagement.Models.DTOs;

namespace EmployeeManagement.DAL.Interfaces
{
    public interface IEmployeeRepository
    {
        List<Employee> GetAll();
        //Employee GetById(int id);
        int Insert(EmployeeDTO employee);
        //Task UpdateAsync(EmployeeUpdateDTO employee);
        Task<Employee?> GetByEmailAsync(string Email);
        bool Update(EmployeeUpdateDTO employeeDto);
        void Delete(int id);
    }
}


