using EmployeeManagement.API.Models;
using EmployeeManagement.DAL.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Models;
using System.Collections.Generic;
using EmployeeManagement.BLL.Interfaces;
using EmployeeManagement.Models.DTOs;

namespace EmployeeManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        public ActionResult<List<Employee>> GetAll()
        {
            return Ok(_employeeService.GetAll());
        }

        [HttpGet("GetEmployeeByEmail")]
        public async Task<IActionResult> GetEmployeeByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return BadRequest("Email is required.");

            var emp = await _employeeService.GetByEmailAsync(email); 

            if (emp == null)
                return NotFound($"Employee with email {email} not found.");

            return Ok(emp); 
        }

        [HttpPost]
        public IActionResult Create(EmployeeDTO employee)
        {
            _employeeService.Insert(employee);
            return Ok("Employee created");
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] EmployeeUpdateDTO dto)
        {
            if (id != dto.EmployeeId)
                return BadRequest("ID mismatch");

            bool updated = _employeeService.Update(dto);

            if (!updated)
                return NotFound("Employee not found");

            return Ok("Employee updated successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _employeeService.Delete(id);
            return Ok("Employee deleted");
        }
    }
}



