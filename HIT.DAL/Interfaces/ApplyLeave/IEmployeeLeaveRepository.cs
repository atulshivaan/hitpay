using HIT.DAL.Models.ApplyLeave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.ApplyLeave
{
    public interface IEmployeeLeaveRepository
    {
        Task<int> CreateEmployeeApplyLeaveAsync(EmployeeLeaveMaster model);
        Task<IEnumerable<EmployeeLeaveMaster>> GetAllEmployeeApplyLeaveAsync();
        Task AddApproverMappingAsync(int applyLeaveId, int approverId);
    }
}
