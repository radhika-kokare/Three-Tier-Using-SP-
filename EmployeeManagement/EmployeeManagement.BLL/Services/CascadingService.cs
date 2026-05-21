using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeManagement.BLL.Interfaces;
using EmployeeManagement.DAL.Interfaces;
using EmployeeManagement.Models;
using global::EmployeeManagement.API.Models;
using System.Collections.Generic;

namespace EmployeeManagement.BLL.Services
{
    public class CascadingService : ICascadingService
    {
        private readonly ICascadingRepository _cascadingRepository;

        public CascadingService(ICascadingRepository cascadingRepository)
        {
            _cascadingRepository = cascadingRepository;
        }

        public List<Country> GetCountries()
        {
            return _cascadingRepository.GetCountries();
        }

        public List<State> GetStatesByCountryId(int countryId)
        {
            return _cascadingRepository.GetStatesByCountryId(countryId);
        }

        public List<City> GetCitiesByStateId(int stateId)
        {
            return _cascadingRepository.GetCitiesByStateId(stateId);
        }
    }
}


