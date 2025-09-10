using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.Work_Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy.Work_Type
{
    public class EmploymentTypeMasterRepository :IEmploymentTypeMasterRepository
    {

        public async Task<int> CreateEmploymentTypeAsync(Models.Policy.Work_Type.EmploymentTypeMaster employmentType)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@EmploymentTypeName", employmentType.EmploymentTypeName);
                parameters.Add("@Description", employmentType.Description);
                parameters.Add("@IsActive", employmentType.IsActive);
                parameters.Add("@CreatedAt", DateTime.UtcNow);
                var sql = @"
                    INSERT INTO EmploymentTypeMaster (EmploymentTypeName, Description, IsActive, CreatedAt)
                    VALUES (@EmploymentTypeName, @Description, @IsActive, @CreatedAt);
                    SELECT CAST(SCOPE_IDENTITY() as int);";
                var newId = await connection.QuerySingleAsync<int>(sql, parameters);
                return newId;

            }
            catch (Exception ex)
            {
                // Log exception
                throw new Exception("Error creating employment type", ex);
            }
        }
    }
}
