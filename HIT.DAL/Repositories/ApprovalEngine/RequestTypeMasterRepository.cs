using Dapper;
using HIT.DAL.Interfaces.ApprovalEngine;
using HIT.DAL.Models.ApprovalEngine;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.ApprovalEngine
{
    public class RequestTypeMasterRepository : BaseRepository, IRequestTypeMasterRepository
    {
        public async Task<int> CreateRequestTypeAsync(RequestTypeMaster requestType)
        {
            try
            {
                using var connection = CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@RequestTypeName", requestType.RequestTypeName);
                parameters.Add("@RequestTypeCode", requestType.RequestTypeCode);
                parameters.Add("@CompanyId", requestType.CompanyId);
                parameters.Add("@CreatedBy", requestType.CreatedBy);
                parameters.Add("@CreatedOn", requestType.CreatedOn);

                string sql = @"INSERT INTO RequestTypeMaster
                                (RequestTypeName, RequestTypeCode, CompanyId, CreatedBy, CreatedOn)
                               VALUES
                                (@RequestTypeName, @RequestTypeCode, @CompanyId, @CreatedBy, @CreatedOn);
                               SELECT CAST(SCOPE_IDENTITY() AS int);";

                return await connection.ExecuteScalarAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<RequestTypeMaster>> GetAllRequestTypesAsync()
        {

            try
            {
                using var connection = CreateConnection();
                string sql = "SELECT * FROM RequestTypeMaster";
                return await connection.QueryAsync<RequestTypeMaster>(sql);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw; // Re-throw the exception after logging it
            }

        }
    }
}
