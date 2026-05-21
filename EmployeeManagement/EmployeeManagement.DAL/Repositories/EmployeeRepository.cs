using EmployeeManagement.DAL.Interfaces;
using EmployeeManagement.DAL.DBHelper;
using EmployeeManagement.Models.DTOs;
using Dapper;
using System.Data;
using EmployeeManagement.API.Models;

namespace EmployeeManagement.DAL.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly DbConnection _db;

        public EmployeeRepository(DbConnection db)
        {
            _db = db;
        }

        public List<Employee> GetAll()
        {
            using IDbConnection conn = _db.CreateConnection();

            var result = conn.Query<Employee>(
                "sp_GetAllEmployees",
                commandType: CommandType.StoredProcedure
            );

            return result?.AsList() ?? new List<Employee>();
        }

        public async Task<Employee?> GetByEmailAsync(string email)
        {
            using IDbConnection conn = _db.CreateConnection();

            return await conn.QueryFirstOrDefaultAsync<Employee>(
                "sp_GetEmployeeByEmail",
                new { Email = email },
                commandType: CommandType.StoredProcedure
            );
        }

        public int Insert(EmployeeDTO employee)
        {
            using IDbConnection conn = _db.CreateConnection();

           
            if (employee.Educations == null || !employee.Educations.Any())
                throw new ArgumentException("Educations are required");

            var eduTable = new DataTable();
            eduTable.Columns.Add("PassYear", typeof(int));
            eduTable.Columns.Add("University", typeof(string));
            eduTable.Columns.Add("College", typeof(string));
            eduTable.Columns.Add("Percentage", typeof(decimal));
            eduTable.Columns.Add("QualificationId", typeof(int));
            eduTable.Columns.Add("Subjects", typeof(string));

            foreach (var edu in employee.Educations)
            {
                eduTable.Rows.Add(
                    edu.PassYear,
                    edu.University,
                    edu.College,
                    edu.Percentage,
                    edu.QualificationId,
                    edu.Subjects
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@Name", employee.Name);
            parameters.Add("@Address", employee.Address);
            parameters.Add("@Email", employee.Email);
            parameters.Add("@MobileNo", employee.MobileNo);
            parameters.Add("@Password", employee.Password);
            parameters.Add("@Gender", employee.Gender);
            parameters.Add("@IsActive", employee.IsActive);
            parameters.Add("@Educations", eduTable.AsTableValuedParameter("dbo.EducationTVP"));
            parameters.Add("@EmployeeId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            conn.Execute(
                "sp_InsertEmployee",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return parameters.Get<int>("@EmployeeId");
        }

        public bool Update(EmployeeUpdateDTO employeeDto)
        {
            using IDbConnection conn = _db.CreateConnection();

            int rows = conn.Execute(
                "sp_UpdateEmployee",
                employeeDto,
                commandType: CommandType.StoredProcedure
            );

            return rows > 0;
        }

        public void Delete(int id)
        {
            using IDbConnection conn = _db.CreateConnection();

            conn.Execute(
                "sp_DeleteEmployee",
                new { EmployeeId = id },
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
