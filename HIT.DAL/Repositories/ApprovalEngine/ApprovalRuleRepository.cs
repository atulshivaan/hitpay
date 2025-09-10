using Dapper;
using HIT.DAL.Interfaces.ApplyLeave;
using HIT.DAL.Models.ApprovalEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.ApprovalEngine
{
    public class ApprovalRuleRepository : BaseRepository,  IApprovalRuleRepository
    {

        public async Task<int> CreateApprovalRuleAsync(ApprovalRule approvalrule)
        {
            try
            {
                using var connection = CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@RequestType", approvalrule.RequestType);
                parameters.Add("@CompanyId", approvalrule.CompanyId);
                parameters.Add("@AllowCustomApprover", approvalrule.AllowCustomApprover); // typo fixed

                var sql = @"
            INSERT INTO ApprovalRules (RequestType, CompanyId, AllowCustomApprover)
            VALUES (@RequestType, @CompanyId, @AllowCustomApprover);
            SELECT CAST(SCOPE_IDENTITY() as int)";

                return await connection.ExecuteScalarAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<ApprovalRule>> GetAllApprovalRulesAsync()
        {
            try
            {
                using var conection = CreateConnection();
                string sql = "Select * from ApprovalRules";
                return await conection.QueryAsync<ApprovalRule>(sql);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }




    }
}
