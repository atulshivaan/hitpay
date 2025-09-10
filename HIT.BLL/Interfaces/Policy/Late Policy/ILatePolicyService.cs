using HIT.Common.DTOs.Policy.LatePolicy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Policy.Late_Policy
{
    public interface ILatePolicyService
    {
        Task <LatePolicyMasterResponse> CreateLatePolicyAsync(LatePolicyMasterRequest latePolicy);
    }
}
