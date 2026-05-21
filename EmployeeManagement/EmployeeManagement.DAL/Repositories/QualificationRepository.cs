using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using EmployeeManagement.DAL.DBHelper;
using EmployeeManagement.DAL.Interfaces;
using EmployeeManagement.Models;
using global::EmployeeManagement.API.Models;
using System.Data;

namespace EmployeeManagement.DAL.Repositories
{
    public class QualificationRepository : IQualificationRepository
    {
        private readonly DbConnection _db;

        public QualificationRepository(DbConnection db)
        {
            _db = db;
        }

        public List<Qualification> GetAllQualifications()
        {
            using IDbConnection conn = _db.CreateConnection();
            return conn.Query<Qualification>(
                "sp_GetAllQualifications",
                commandType: CommandType.StoredProcedure
            ).AsList();
        }

        public List<Education> GetEducationByEmployeeId(int employeeId)
        {
            using IDbConnection conn = _db.CreateConnection();
            return conn.Query<Education>(
                "sp_GetEducationByEmployeeId",
                new { EmployeeId = employeeId },
                commandType: CommandType.StoredProcedure
            ).AsList();
        }

        public List<Subject> GetSubjectsByQualificationId(int qualificationId)
        {
            using IDbConnection conn = _db.CreateConnection();
            return conn.Query<Subject>(
                "sp_GetSubjectsByQualificationId",
                new { QualificationId = qualificationId },
                commandType: CommandType.StoredProcedure
            ).AsList();
        }
    }
}


