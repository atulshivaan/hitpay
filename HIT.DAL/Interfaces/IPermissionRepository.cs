using HIT.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces
{
    public interface IPermissionRepository
    {
        Task<int> CreateAsync(Permission permission);
        Task<bool> UpdateAsync(Permission permission);
        Task<List<Permission>> GetByAdminIdAsync(int adminUserId);
        Task<Permission?> GetByAdminIdAndModuleAsync(int adminUserId, int moduleId);
        
    }
}
