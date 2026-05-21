using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Models.DTOs
{
    public class EducationDTO
    {
        public int EmployeeId { get; set; }
        public int PassYear { get; set; }
        public string? University { get; set; }
        public string? College { get; set; }
        public decimal? Percentage { get; set; }
        public int QualificationId { get; set; }
        public string? Subjects { get; set; }
    }
}
