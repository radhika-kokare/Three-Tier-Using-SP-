using EmployeeManagement.DAL.Interfaces;
using EmployeeManagement.Models.DTOs;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using EmployeeManagement.Models.Response;
using Microsoft.EntityFrameworkCore;
using static EmployeeManagement.Models.DTOs.EmployeeManagementDTO;

namespace EmployeeManagement.Repository
{
   
    public class LoginRepository : ILoginRepository
    {
        private readonly string _connectionString;

        public LoginRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("dbcs");
        }


        public async Task<LoginResultDTO?> LoginAsync(LoginDTO dto)
        {
            using IDbConnection conn = new SqlConnection(_connectionString);

            return await conn.QueryFirstOrDefaultAsync<LoginResultDTO>(
                "dbo.sp_LoginUser",
                new
                {
                    Email = dto.Email,
                    Password = dto.Password
                },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<int?> GetUserIdByEmailAsync(string email)
        {
            using IDbConnection conn = new SqlConnection(_connectionString);

            return await conn.QueryFirstOrDefaultAsync<int?>(
                "SELECT UserId FROM Users WHERE Email = @Email AND IsActive = 1",
                new { Email = email }
            );
        }


        public async Task UpdateOtpAsync(int userId, string otp, DateTime otpExpiry)
        {
            using IDbConnection conn = new SqlConnection(_connectionString);

            await conn.ExecuteAsync(
                "sp_UpdateUserOtp",
                new
                {
                    UserId = userId,     
                    Otp = otp,
                    OtpExpiry = otpExpiry
                },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<string> ResetPasswordAsync(EmployeeManagementDTO.ResetPasswordDTO resetPasswordDTO)
        {
            using IDbConnection conn = new SqlConnection(_connectionString);

            var result = await conn.ExecuteScalarAsync<string>(
                "sp_ResetUserPassword",
                new
                {
                    resetPasswordDTO.Email,
                    resetPasswordDTO.Otp,
                    resetPasswordDTO.NewPassword
                },
                commandType: CommandType.StoredProcedure
            );

            return result ?? "Something went wrong.";
        }

        
        public async Task<string> ChangePasswordAsync(ChangePasswordDTO changePasswordDTO)
        {
            using IDbConnection conn = new SqlConnection(_connectionString);

            var result = await conn.ExecuteScalarAsync<string>(
                "sp_ChangeUserPassword",
                new
                {
                    changePasswordDTO.Email,
                    changePasswordDTO.CurrentPassword,
                    changePasswordDTO.NewPassword
                },
                commandType: CommandType.StoredProcedure
            );

            return result ?? "Something went wrong.";
        }
    }
}



