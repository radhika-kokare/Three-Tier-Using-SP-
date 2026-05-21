using EmployeeManagement.Models.DTOs;
using EmployeeManagement.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static EmployeeManagement.Models.DTOs.EmployeeManagementDTO;

namespace EmployeeManagement.DAL.Interfaces
{
    public interface ILoginRepository
    {
        Task<LoginResultDTO?> LoginAsync(LoginDTO dto);

        Task<int?> GetUserIdByEmailAsync(string email);

        Task UpdateOtpAsync(int userId, string otp, DateTime otpExpiry);

        Task<string> ResetPasswordAsync(ResetPasswordDTO resetPasswordDTO);

        Task<string> ChangePasswordAsync(ChangePasswordDTO changePasswordDTO);

    }
}
