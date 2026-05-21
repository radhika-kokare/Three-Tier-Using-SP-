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
    public class QualificationController : ControllerBase
    {
        private readonly IQualificationService _qualificationService;

        public QualificationController(IQualificationService qualificationService)
        {
            _qualificationService = qualificationService;
        }

        [HttpGet("Qualifications")]
        public ActionResult<List<Qualification>> GetQualifications()
        {
            return Ok(_qualificationService.GetAllQualifications());
        }

        [HttpGet("Education/{employeeId}")]
        public ActionResult<List<Education>> GetEducation(int employeeId)
        {
            return Ok(_qualificationService.GetEducationByEmployeeId(employeeId));
        }

        [HttpGet("Subjects/{qualificationId}")]
        public ActionResult<List<Subject>> GetSubjectsByQualification(int qualificationId)
        {
            return Ok(_qualificationService.GetSubjectsByQualificationId(qualificationId));
        }
    }
}



