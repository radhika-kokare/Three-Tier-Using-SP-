using EmployeeManagement.API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.BLL.Interfaces;
using EmployeeManagement.Models;
using System.Collections.Generic;

namespace EmployeeManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CascadingController : ControllerBase
    {
        private readonly ICascadingService _cascadingService;

        public CascadingController(ICascadingService cascadingService)
        {
            _cascadingService = cascadingService;
        }

        [HttpGet("Countries")]
        public ActionResult<List<Country>> GetCountries()
        {
            return Ok(_cascadingService.GetCountries());
        }

        [HttpGet("States/{countryId}")]
        public ActionResult<List<State>> GetStates(int countryId)
        {
            return Ok(_cascadingService.GetStatesByCountryId(countryId));
        }

        [HttpGet("Cities/{stateId}")]
        public ActionResult<List<City>> GetCities(int stateId)
        {
            return Ok(_cascadingService.GetCitiesByStateId(stateId));
        }
    }
}



