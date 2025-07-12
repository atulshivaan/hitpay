using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.DAL.Models;

namespace HIT.Common.Interfaces
{
    public interface ITokenHelper
    {
        string GenerateJwt(User user);
        string GenerateEmployeeJwt(int employeeId, string email);
    }
}
