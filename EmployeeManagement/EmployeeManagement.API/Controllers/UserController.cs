using EmployeeManagement.BLL.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Models.DTOs;
using EmployeeManagement.Models;
using EmployeeManagement.API.Models;
using EmployeeManagement.DAL.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using EmployeeManagement.BLL.Services;



namespace EmployeeManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        //[HttpPost]
        //public IActionResult Create(UserDTO user)
        //{
        //    _UserService.Insert(user);
        //    return Ok("user created");
        //}

        
        [HttpPost]
        public async Task<IActionResult> Create(UserDTO user)
        {
            try
            {
                await _userService.CreateUser(user);

                return Ok(new
                {
                    message = "User created successfully"
                });
            }
            catch (ApplicationException ex) when (ex.Message == "EMAIL_ALREADY_EXISTS")
            {
                return Conflict(new
                {
                    message = "Email already exists"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Internal server error"
                });
            }
        }

    }
}
