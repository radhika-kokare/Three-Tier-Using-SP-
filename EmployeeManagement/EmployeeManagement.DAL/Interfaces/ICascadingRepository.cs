using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeManagement.Models;
using global::EmployeeManagement.API.Models;

namespace EmployeeManagement.DAL.Interfaces
{
    public interface ICascadingRepository
    {
        List<Country> GetCountries();
        List<State> GetStatesByCountryId(int countryId);
        List<City> GetCitiesByStateId(int stateId);
    }
}


