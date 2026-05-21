using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Models.DTOs
{
    namespace EmployeeManagement.Models.Response
    {
        public class ChangePasswordResponse
        {
            public bool IsSuccess { get; set; }
            public string Message { get; set; } = string.Empty;
        }
    }
}
