using Dapper;
using HIT.DAL.Interfaces.ApprovalEngine;
using HIT.DAL.Models.ApprovalEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.ApprovalEngine
{
    public class ApprovalMasterRepository : BaseRepository, IApprovalMasterRepository
    { 

        public async Task<int> CreateApprovalMasterAsync(ApprovalMasterModel approvalMaster)
        {
          

            try
            {
                using var connection = CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@GenericRequestId", approvalMaster.GenericRequestId);
                parameters.Add("@ApproverId", approvalMaster.ApproverId);
                parameters.Add("@StatusId", approvalMaster.StatusId);
                parameters.Add("@CompanyId", approvalMaster.CompanyId);
                parameters.Add("Comments", approvalMaster.Comments);
                parameters.Add("CreatedOn", approvalMaster.CreatedOn);
                parameters.Add("UpdatedOn", approvalMaster.UpdatedOn);
                parameters.Add("IsActive", approvalMaster.IsActive);

                string sql = @"
                INSERT INTO ApprovalMaster 
                (GenericRequestId, ApproverId, StatusId, CompanyId, Comments, CreatedOn, UpdatedOn, IsActive)
                VALUES 
                (@GenericRequestId, @ApproverId, @StatusId, @CompanyId, @Comments, @CreatedOn, @UpdatedOn, @IsActive);
                SELECT CAST(SCOPE_IDENTITY() as int)";
                return await connection.ExecuteScalarAsync<int>(sql, parameters);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<ApprovalMasterModel>> GetAllApprovalMastersAsync()
        {
            
            try
            {
                using var connection = CreateConnection();
                string sql = "SELECT * FROM ApprovalMaster ";
                return await connection.QueryAsync<ApprovalMasterModel>(sql);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }




    }
}
