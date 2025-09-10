using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.RoleListMaster;
using HIT.DAL.Models.RoleListMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.RoleListMaster
{
    public class EmployeeRoleMappingRepository : IEmployeeRoleMappingRepository
    {

        public async Task<int> CreateEmployeeRoleMappingAsync(EmployeeRoleMapping employeeRoleMapping)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeId", employeeRoleMapping.EmployeeId);
                parameters.Add("@EmployeeName", employeeRoleMapping.EmployeeName);
                parameters.Add("@RoleId", employeeRoleMapping.RoleId);
                parameters.Add("@RoleName", employeeRoleMapping.RoleName);
                parameters.Add("@CompanyId", employeeRoleMapping.CompanyId);
                parameters.Add("@AssignedAt", employeeRoleMapping.AssignedAt);
                parameters.Add("@AssignedBy", employeeRoleMapping.AssignedBy);
                var sql = @"
INSERT INTO EmployeeRoleMapping (EmployeeId, EmployeeName, RoleId, RoleName, CompanyId, AssignedAt, AssignedBy)
VALUES (@EmployeeId, @EmployeeName, @RoleId, @RoleName, @CompanyId, @AssignedAt, @AssignedBy);
SELECT CAST(SCOPE_IDENTITY() as int);";
                var newId = await connection.QuerySingleAsync<int>(sql, parameters);
                return newId;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the employee role mapping.", ex);
            }
        }

        public async Task<IEnumerable<EmployeeRoleMapping>> GetAllEmployeeRoleMappingsAsync()
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = "SELECT * FROM EmployeeRoleMapping";
                var result = await connection.QueryAsync<EmployeeRoleMapping>(sql);
                return result.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving employee role mappings.", ex);
            }
        }
    }
}
