using HIT.DAL.Models.Policy.AttendancePolicyMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Policy.AttendancePolicy
{
    public interface IAttendancePolicyRepository
    {
        Task <int> CreateAttendancePolicyAsync(AttendancePolicyMaster model);

    }
}
