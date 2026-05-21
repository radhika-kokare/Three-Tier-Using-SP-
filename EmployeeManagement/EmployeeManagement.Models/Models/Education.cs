using System;
using System.Collections.Generic;

namespace EmployeeManagement.API.Models
{
    public partial class Education
    {
        public int EducationId { get; set; }
        public int EmployeeId { get; set; }
        public int PassYear { get; set; }
        public string? University { get; set; }
        public string? College { get; set; }
        public decimal? Percentage { get; set; }
        public int QualificationId { get; set; }
        public string? Subjects { get; set; }
        public virtual Employee Employee { get; set; } = null!;
        public virtual Qualification Qualification { get; set; } = null!;
    }
}
