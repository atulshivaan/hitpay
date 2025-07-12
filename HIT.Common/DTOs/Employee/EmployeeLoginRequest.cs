using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Employee
{
    public class EmployeeLoginRequest
    {
        public string WorkEmail { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
