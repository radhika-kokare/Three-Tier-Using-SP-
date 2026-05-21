using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace EmployeeManagement.Models.DTOs
{
    public class EmployeeManagementDTO
    {
        public class LoginDTO
        {
            [JsonPropertyName("email")]
            public string? Email { get; set; } = string.Empty;

            [JsonPropertyName("password")]
            public string? Password { get; set; } = string.Empty;
        }
        public class ResetPasswordDTO
        {
            [JsonPropertyName("email")]
            public string? Email { get; set; } = string.Empty;

            [JsonPropertyName("otp")]
            public string? Otp { get; set; }

            [JsonPropertyName("newPassword")]
            public string? NewPassword { get; set; } = string.Empty;
        }
    }
}
