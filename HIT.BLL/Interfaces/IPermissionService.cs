using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.Common.DTOs.Permission;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace HIT.BLL.Interfaces
{
    public interface IPermissionService
    {
        Task<int> CreateOrUpdateAsync(PermissionRequest request);
        Task<List<PermissionResponse>> GetByAdminAsync(int adminUserId);
    }
}
