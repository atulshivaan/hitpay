using HIT.Common.DTOs.Auth;
using HIT.Common.DTOs.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HIT.BLL.Interfaces
{
    public interface IEmployeeAuthService
    {
        Task<BaseResponse> SetupEmployeePasswordAsync(SetupPasswordRequest request);
        Task<EmployeeLoginResponse> EmployeeLoginAsync(EmployeeLoginRequest request);
    }
}
