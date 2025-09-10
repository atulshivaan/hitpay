using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.ApplyLeave;
using HIT.DAL.Models.ApplyLeave;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.ApplyLeave
{
    public class EmployeeLeaveRepository : IEmployeeLeaveRepository
    {
        public async Task<int> CreateEmployeeApplyLeaveAsync(EmployeeLeaveMaster model)
        {
            using var connection = DbContextHelper.GetConnection();

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeId", model.EmployeeId);
                parameters.Add("@CompanyId", model.CompanyId);
                parameters.Add("@LeaveTypeId", model.LeaveTypeId);
                parameters.Add("@LeaveName", model.LeaveName);
                parameters.Add("@LeaveCode", model.LeaveCode);
                parameters.Add("@FromDate", model.FromDate);
                parameters.Add("@ToDate", model.ToDate);
                parameters.Add("@Reason", model.Reason);
                parameters.Add("@Status", model.Status);
                parameters.Add("@ApprovedBy", model.ApprovedBy);
                parameters.Add("@SubmittedBy", model.SubmittedBy);
                parameters.Add("@CreatedOn", model.CreatedOn);
                parameters.Add("@UpdatedOn", model.UpdatedOn);

                // DEBUG: log the parameters
                Console.WriteLine("[DEBUG] CreateEmployeeApplyLeave Parameters:");
                foreach (var paramName in parameters.ParameterNames)
                {
                    Console.WriteLine($"{paramName} = {parameters.Get<object>(paramName)}");
                }

                var sql = @"
                    INSERT INTO EmployeeApplyLeaves(
                        EmployeeId, CompanyId, LeaveTypeId, LeaveName, LeaveCode, 
                        FromDate, ToDate, Reason, Status, ApprovedBy, SubmittedBy, CreatedOn, UpdatedOn)
                    VALUES(
                        @EmployeeId, @CompanyId, @LeaveTypeId, @LeaveName, @LeaveCode, 
                        @FromDate, @ToDate, @Reason, @Status, @ApprovedBy, @SubmittedBy, @CreatedOn, @UpdatedOn
                    );
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                var newId = await connection.QuerySingleAsync<int>(sql, parameters);
                return newId;
            }
            catch (Exception ex)
            {
                // Log full exception details
                Console.WriteLine("[ERROR] Failed to create EmployeeApplyLeave:");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                throw; // rethrow so your API middleware can still return 500
            }
        }
        public async Task AddApproverMappingAsync(int applyLeaveId, int approverId)
        {
            using var connection = DbContextHelper.GetConnection();
            var sql = @"INSERT INTO LeaveApproverMapping (ApplyLeaveId, ApproverId)
                VALUES (@ApplyLeaveId, @ApproverId)";
            await connection.ExecuteAsync(sql, new { ApplyLeaveId = applyLeaveId, ApproverId = approverId });
        }

        public async Task<IEnumerable<EmployeeLeaveMaster>> GetAllEmployeeApplyLeaveAsync()
        {
            using var connection = DbContextHelper.GetConnection();

            try
            {
                var sql = "SELECT * FROM EmployeeApplyLeaves";
                var result = await connection.QueryAsync<EmployeeLeaveMaster>(sql);
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] Failed to retrieve EmployeeApplyLeaves:");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                throw;
            }
        }
    }
}
