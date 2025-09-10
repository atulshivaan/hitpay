using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.DAL.Models.Attendance;
using HIT.DAL.Models.EmployeeEntity;
using HIT.DAL.Models.RoleListMaster;


namespace HIT.DAL.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<int> CreateAsync(Employee employee);
        Task<Employee?> GetByIdAsync(int id);
        Task<List<Employee>> GetAllAsync();
        Task<bool> UpdateAsync(Employee employee);         
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Employee>> GetAllByCompanyIdAsync(int companyId);

       

    }
}
