using HIT.DAL.Models;
using HIT.DAL.Models.Salary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Salary
{
    public interface ISalaryRepository
    {
        Task<SalaryEntity> InsertOrUpdateSalaryAsync(SalaryEntity salary);
        Task<SalaryEntity> GetSalaryByIdAsync(int salaryId, int companyId);
        Task<IEnumerable<SalaryEntity>> GetSalaryByEmployeeAsync(int employeeId, int year, int month);
        Task<IEnumerable<(int Month, int Year)>> GetSalaryPeriodsByEmployeeAsync(int employeeId);
        Task<IEnumerable<SalaryEntity>> GetAllSalariesByCompanyAsync(int companyId);
    }
}
