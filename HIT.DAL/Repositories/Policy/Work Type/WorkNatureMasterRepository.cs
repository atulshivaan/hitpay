using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.Work_Type;
using HIT.DAL.Models.Policy.Work_Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy.Work_Type
{
    public class WorkNatureMasterRepository :IWorkNatureMasterRepository
    {
        public async Task<int> CreateWorkNatureAsync(WorkNatureMaster workNature)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@WorkNatureName", workNature.WorkNatureName);
                parameters.Add("@Description", workNature.Description);
                parameters.Add("@IsActive", workNature.IsActive);
                parameters.Add("@CreatedDate", DateTime.UtcNow);
                parameters.Add("@CreatedBy", workNature.CreatedBy);
                var sql = @"
                    INSERT INTO WorkNatureMaster (WorkNatureName, Description, IsActive, CreatedDate, CreatedBy)
                    VALUES (@WorkNatureName, @Description, @IsActive, @CreatedDate, @CreatedBy);
                    SELECT CAST(SCOPE_IDENTITY() as int);";
                var newId = await connection.QuerySingleAsync<int>(sql, parameters);
                return newId;
            }
            catch (Exception ex)
            {
                // Log exception
                throw new Exception("Error creating category", ex);
            }
        }


    }
}
