using HIT.Common.DTOs.Policy.AttendancePolicy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Policy.AttendancePolicy
{
    public interface IAttendancePolicyService
    {
        Task<AttendancePolicyResponse> CreateAttendencePolicyAsync(AttendancePolicyRequest dto);
    }
}
