using Azure.Core;
using EmployeeManagement.BLL.Helpers;
using EmployeeManagement.BLL.Interfaces;
using EmployeeManagement.DAL.Interfaces;
using EmployeeManagement.DAL.Repositories;
using EmployeeManagement.Helper;
using EmployeeManagement.Models.DTOs;
using EmployeeManagement.Models.DTOs.EmployeeManagement.Models.Response;
using EmployeeManagement.Models.Response;
using System.Net;
using System.Net.Mail;
using static EmployeeManagement.Models.DTOs.EmployeeManagementDTO;
using BCrypt.Net;


namespace EmployeeManagement.BLL.Services
{
    public class LoginService : ILoginService
    {
        private readonly IUserRepository _userRepository;
        private readonly ILoginRepository _loginRepository;
        private readonly JwtTokenHelper _jwtTokenHelper;

        public LoginService(
            IUserRepository userRepository,
            ILoginRepository loginRepository,
            JwtTokenHelper jwtTokenHelper)
        {
            _userRepository = userRepository
                ?? throw new ArgumentNullException(nameof(userRepository));

            _loginRepository = loginRepository
                ?? throw new ArgumentNullException(nameof(loginRepository));

            _jwtTokenHelper = jwtTokenHelper
                ?? throw new ArgumentNullException(nameof(jwtTokenHelper));
        }

        public async Task<LoginResultDTO?> LoginAsync(LoginDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("Email is required");

            if (string.IsNullOrWhiteSpace(dto.Password))
                throw new ArgumentException("Password is required");

            var user = await _userRepository.GetByEmailAsync(dto.Email.Trim());

            if (user == null)
                return null;

           
            var decryptPassword = EncryptionHelper.Decrypt(user.Password);

        
            if (decryptPassword != dto.Password)
                return null;

            var token = _jwtTokenHelper.GenerateToken(
                user.UserId,
                user.Email
            );

            return new LoginResultDTO
            {
                UserId = user.UserId,
                Email = user.Email,
                Name = user.Name,
                Token = token
            };
        }



        public async Task<string?> SendOTPAsync(string email)
        {
            int? userId = await _loginRepository.GetUserIdByEmailAsync(email);

            if (userId == null)
                return null;

            string otp = GenerateOtp();
            DateTime otpExpiry = DateTime.Now.AddMinutes(10);


            await _loginRepository.UpdateOtpAsync(userId.Value, otp, otpExpiry);
            SendOtpEmail(email, otp);


            return otp;
        }

        private void SendOtpEmail(string toEmail, string otp)
        {
            var fromAddress = new MailAddress("radhikakokare29@gmail.com", "MyApp");
            var toAddress = new MailAddress(toEmail);
            const string fromPassword = "uelv ygrr qwoh xiti";

            var smtp = new SmtpClient
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            };

            using var message = new MailMessage(fromAddress, toAddress)
            {
                Subject = "OTP for Password Reset",
                Body = $"Your OTP is: {otp}"
            };

            smtp.Send(message);
        }

        private string GenerateOtp()
        {
            return new Random().Next(100000, 999999).ToString();
        }

       
        public async Task<ResetPasswordResponse> ResetPasswordAsync(ResetPasswordDTO dto)
        {
            var message = await _loginRepository.ResetPasswordAsync(dto);

            return new ResetPasswordResponse
            {
                IsSuccess = message == "Password reset successful.",
                Message = message
            };
        }

       
        public async Task<ChangePasswordResponse> ChangePasswordAsync(ChangePasswordDTO dto)
        {
            if (dto.NewPassword != dto.ConfirmNewPassword)
            {
                return new ChangePasswordResponse
                {
                    IsSuccess = false,
                    Message = "New password and confirm password do not match."
                };
            }

            var message = await _loginRepository.ChangePasswordAsync(dto);

            return new ChangePasswordResponse
            {
                IsSuccess = message == "Password changed successfully.",
                Message = message
            };
        }
    }
}

