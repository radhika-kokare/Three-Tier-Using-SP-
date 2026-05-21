using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeManagement.BLL.Interfaces;
using EmployeeManagement.DAL.Interfaces;
using EmployeeManagement.Models;
using global::EmployeeManagement.API.Models;

namespace EmployeeManagement.BLL.Services
{
    public class QualificationService : IQualificationService
    {
        private readonly IQualificationRepository _qualificationRepository;

        public QualificationService(IQualificationRepository qualificationRepository)
        {
            _qualificationRepository = qualificationRepository;
        }

        public List<Qualification> GetAllQualifications()
            => _qualificationRepository.GetAllQualifications();

        public List<Education> GetEducationByEmployeeId(int employeeId)
            => _qualificationRepository.GetEducationByEmployeeId(employeeId);

        public List<Subject> GetSubjectsByQualificationId(int qualificationId)
            => _qualificationRepository.GetSubjectsByQualificationId(qualificationId);
    }
}


