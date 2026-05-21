using System;
using System.Collections.Generic;

namespace EmployeeManagement.API.Models
{
    public partial class Country
    {
        public Country()
        {
            States = new HashSet<State>();
        }

        public int CountryId { get; set; }
        public string? CountryName { get; set; } = null!;
        public virtual ICollection<State> States { get; set; }
    }
}
