using HIT.Common.DTOs.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Employee
{
    public interface IPersonalDetailsService
    {
        Task<bool> SavePersonalDetailsAsync(EmployeePersonalDetailsRequest request);
        Task<EmployeePersonalDetailsRequest?> GetPersonalDetailsAsync(int employeeId);
    }
}
