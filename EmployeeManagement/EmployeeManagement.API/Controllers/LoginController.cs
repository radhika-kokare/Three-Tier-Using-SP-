using EmployeeManagement.BLL.Interfaces;
using EmployeeManagement.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static EmployeeManagement.Models.DTOs.EmployeeManagementDTO;
using EmployeeManagement.Helper;
using EmployeeManagement.Models.Response;


namespace EmployeeManagement.API.Controllers
{
    

    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _loginService;

        public LoginController(ILoginService loginService)
        {
            _loginService = loginService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDto)
        {
            var result = await _loginService.LoginAsync(loginDto);

            if (result == null)
                return Unauthorized("Invalid email or password");

            return Ok(new 
            {
                result,
                Message = "Login successful"
            });
        }

        [HttpPost("SendOTP")]
        public async Task<IActionResult> SendOtp(string Email)
        {
            var otp = await _loginService.SendOTPAsync(Email);
            if (otp != null)
            {
                return Ok(new { message = "OTP sent to your email", otp });
            }
            return BadRequest(new { message = "User not found" });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] EmployeeManagementDTO.ResetPasswordDTO resetPasswordDTO)
        {
            var result = await _loginService.ResetPasswordAsync(resetPasswordDTO);

            if (!result.IsSuccess)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDTO changePasswordDTO)
        {
            var result = await _loginService.ChangePasswordAsync(changePasswordDTO);

            if (!result.IsSuccess)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }
    }
}



