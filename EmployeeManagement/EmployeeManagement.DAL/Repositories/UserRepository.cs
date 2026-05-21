using Dapper;
using EmployeeManagement.DAL.Interfaces;
using EmployeeManagement.Models.DTOs;
using System.Data;

using EmployeeManagement.DAL.DBHelper;
using EmployeeManagement.API.Models;
using Microsoft.Data.SqlClient;


namespace EmployeeManagement.DAL.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DbConnection _db;

        public UserRepository(DbConnection db)
        {
            _db = db;
        }
       

        public int Insert(UserDTO user)
        {
            using IDbConnection conn = _db.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Name", user.Name);
            parameters.Add("@Email", user.Email);
            parameters.Add("@Password", user.Password); 
            parameters.Add("@IsActive", user.IsActive);
            parameters.Add("@CreatedDate", user.CreatedDate);
            parameters.Add("@Otp", user.Otp);
            parameters.Add("@ExpiryTime", user.ExpiryTime);
            parameters.Add("@OtpExpiry", user.Otpexpiry);

            parameters.Add("@UserId", dbType: DbType.Int32, direction: ParameterDirection.Output);


            try
            {
                conn.Execute(
                    "dbo.sp_InsertUser",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return parameters.Get<int>("@UserId");
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                
                throw new ApplicationException("EMAIL_ALREADY_EXISTS");
            }
        }

        public async Task<UserDTO?> GetByEmailAsync(string email)
        {
            using IDbConnection conn = _db.CreateConnection();

            return await conn.QueryFirstOrDefaultAsync<UserDTO>(
                "dbo.sp_GetUserByEmail",
                new { Email = email },
                commandType: CommandType.StoredProcedure
            );
        }

    }
}
