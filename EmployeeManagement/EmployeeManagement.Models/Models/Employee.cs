using System;
using System.Collections.Generic;
using EmployeeManagement.Models;

namespace EmployeeManagement.API.Models
{
    public partial class Employee
    {
        public Employee()
        {
            Educations = new HashSet<Education>();
        }

        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string MobileNo { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string? Gender { get; set; }
        public bool? IsDelete { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? Otp { get; set; }
        public DateTime? OtpExpiration { get; set; }
        public virtual ICollection<Education> Educations { get; set; }
    }
}
