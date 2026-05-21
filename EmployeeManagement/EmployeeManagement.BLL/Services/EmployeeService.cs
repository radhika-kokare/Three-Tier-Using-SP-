using EmployeeManagement.Models;
using EmployeeManagement.API.Models;
using EmployeeManagement.BLL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeManagement.DAL.Interfaces;
using EmployeeManagement.Models.DTOs;
using EmployeeManagement.BLL.Helpers;


namespace EmployeeManagement.BLL.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public List<Employee> GetAll()
        {
            return _employeeRepository.GetAll();
        }

        public async Task<Employee?> GetByEmailAsync(string Email)
        {
            return await _employeeRepository.GetByEmailAsync(Email);
        }
        public void Insert(EmployeeDTO employee)
        {

            employee.Password = EncryptionHelper.Encrypt(employee.Password);

            _employeeRepository.Insert(employee);
        }

        public bool Update(EmployeeUpdateDTO employeeDto)
        {
            if (employeeDto == null || employeeDto.EmployeeId <= 0)
                throw new ArgumentException("Invalid employee data");

            //var existing = _employeeRepository.GetById(employeeDto.EmployeeId);
            //if (existing == null)
            //    return false;

            return _employeeRepository.Update(employeeDto);
        }

        public void Delete(int id)
        {
            _employeeRepository.Delete(id);
        }
    }
}

