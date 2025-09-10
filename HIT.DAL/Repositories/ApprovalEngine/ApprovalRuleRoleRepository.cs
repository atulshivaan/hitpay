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
    public class ApprovalRuleRoleRepository : BaseRepository, IApprovalRuleRoleRespository
    {

        public async Task<int> CreateApprovalRuleRopeAync(ApprovalRuleRole approvalRuleRole)
        {
            try
            {
                using var connection = CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@RuleId", approvalRuleRole.RuleId);
                parameters.Add("@RoleId", approvalRuleRole.RoleId);
                parameters.Add("CompanyId", approvalRuleRole.CompanyId);
                parameters.Add("@SequenceOrder", approvalRuleRole.SequenceOrder);
                var sql = @"
            INSERT INTO ApprovalRuleRoles (RuleId, RoleId, SequenceOrder, CompanyId)
            VALUES (@RuleId, @RoleId, @SequenceOrder, @CompanyId);
            SELECT CAST(SCOPE_IDENTITY() as int)";
                return await connection.ExecuteScalarAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;

            }
        }
        public async Task<IEnumerable<ApprovalRuleRole>> GetAllApprovalRuleRolesAsync()
        {
            try
            {
                using var connection = CreateConnection();
                string sql = "Select * from ApprovalRuleRoles";
                return await connection.QueryAsync<ApprovalRuleRole>(sql);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }
    }
}
