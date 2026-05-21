using System;
using System.Collections.Generic;

namespace EmployeeManagement.API.Models
{
    public partial class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = null!;
        public int QualificationId { get; set; }
        public bool? IsActive { get; set; }

        public virtual Qualification Qualification { get; set; } = null!;
    }
}
