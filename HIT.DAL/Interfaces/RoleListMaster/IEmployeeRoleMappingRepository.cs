using HIT.DAL.Models.RoleListMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.RoleListMaster
{
    public interface IEmployeeRoleMappingRepository
    {
        Task <int> CreateEmployeeRoleMappingAsync(EmployeeRoleMapping employeeRoleMapping);
        Task<IEnumerable<EmployeeRoleMapping>> GetAllEmployeeRoleMappingsAsync();
    }
}
