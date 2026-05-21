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
    public class CascadingRepository : ICascadingRepository
    {
        private readonly DbConnection _db;

        public CascadingRepository(DbConnection db)
        {
            _db = db;
        }

        public List<Country> GetCountries()
        {
            using IDbConnection conn = _db.CreateConnection();
            return conn.Query<Country>(
                "sp_GetAllCountries",
                commandType: CommandType.StoredProcedure
            ).AsList();
        }

        public List<State> GetStatesByCountryId(int countryId)
        {
            using IDbConnection conn = _db.CreateConnection();
            return conn.Query<State>(
                "sp_GetStatesByCountryId",
                new { CountryId = countryId },
                commandType: CommandType.StoredProcedure
            ).AsList();
        }

        public List<City> GetCitiesByStateId(int stateId)
        {
            using IDbConnection conn = _db.CreateConnection();
            return conn.Query<City>(
                "sp_GetCitiesByStateId",
                new { StateId = stateId },
                commandType: CommandType.StoredProcedure
            ).AsList();
        }
    }
}


