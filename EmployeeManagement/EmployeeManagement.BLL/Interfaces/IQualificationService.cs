using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeManagement.Models;
using global::EmployeeManagement.API.Models;

namespace EmployeeManagement.BLL.Interfaces
{
    public interface IQualificationService
    {
        List<Qualification> GetAllQualifications();
        List<Education> GetEducationByEmployeeId(int employeeId);
        List<Subject> GetSubjectsByQualificationId(int qualificationId);
    }
}


