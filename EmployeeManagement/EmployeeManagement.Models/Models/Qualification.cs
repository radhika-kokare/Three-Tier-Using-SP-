using System;
using System.Collections.Generic;

namespace EmployeeManagement.API.Models
{
    public partial class Qualification
    {
        public Qualification()
        {
            Educations = new HashSet<Education>();
            Subjects = new HashSet<Subject>();
        }

        public int QualificationId { get; set; }
        public string QualificationName { get; set; } = null!;

        public virtual ICollection<Education> Educations { get; set; }
        public virtual ICollection<Subject> Subjects { get; set; }
    }
}
