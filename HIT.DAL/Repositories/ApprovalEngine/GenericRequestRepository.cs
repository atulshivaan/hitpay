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
    public class GenericRequestRepository: BaseRepository , IGenericRequestRepository
    {
        public async Task<int> CreateGeneraicMastersync(GenericRequestMaster model)
        {
            try
            {
                using var connection = CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@RequestTypeId", model.RequestTypeId);
                parameters.Add("@EmployeeId", model.EmployeeId);
                parameters.Add("@CompanyId", model.CompanyId);
                parameters.Add("@StatusId", model.StatusId);
                parameters.Add("@CreatedOn", model.CreatedOn);
                parameters.Add("@IsActive", model.IsActive);

                string sql = @"
                    INSERT INTO GenericRequestMaster (RequestTypeId, EmployeeId, CompanyId, StatusId, CreatedOn, IsActive)
                    VALUES (@RequestTypeId, @EmployeeId, @CompanyId, @StatusId, @CreatedOn, @IsActive);
                    SELECT CAST(SCOPE_IDENTITY() as int)";

                return await connection.ExecuteScalarAsync<int>(sql, parameters);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<GenericRequestMaster>> GetAllGenericRequestMastersAsync()
        {
            try
            {
                using var connection = CreateConnection();
                string sql = "SELECT * FROM GenericRequestMaster";
                return await connection.QueryAsync<GenericRequestMaster>(sql);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }
    }
}
