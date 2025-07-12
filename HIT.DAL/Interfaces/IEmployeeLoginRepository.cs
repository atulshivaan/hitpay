using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.DAL.Models.Employee;

namespace HIT.DAL.Interfaces
{
    public interface IEmployeeLoginRepository
    {
        Task<EmployeeLogin?> GetByEmployeeIdAsync(int employeeId);
        Task<EmployeeLogin?> GetByEmailAsync(string email);
        Task<bool> SavePasswordAsync(int employeeId, string hashedPassword);
        Task<string> GetEmployeeNameByIdAsync(int employeeId);
        Task<Employee> GetEmployeeByWorkEmailAsync(string workEmail);
        Task<EmployeeLogin?> GetLoginWithEmployeeInfoAsync(string workEmail);

    }
}
