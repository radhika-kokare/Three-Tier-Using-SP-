using EmployeeManagement.Models.DTOs;
using EmployeeManagement.Models.DTOs.EmployeeManagement.Models.Response;
using EmployeeManagement.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static EmployeeManagement.Models.DTOs.EmployeeManagementDTO;

namespace EmployeeManagement.BLL.Interfaces
{
    public interface ILoginService
    {
        Task<LoginResultDTO?> LoginAsync(LoginDTO dto);

        Task<string?> SendOTPAsync(string email);

        Task<ResetPasswordResponse> ResetPasswordAsync(ResetPasswordDTO resetPasswordDTO);

        Task<ChangePasswordResponse> ChangePasswordAsync(ChangePasswordDTO changePasswordDTO);
    }
}






