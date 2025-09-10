using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.AttendancePolicy;
using HIT.DAL.Models.Policy.AttendancePolicyMaster;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text.Json;

namespace HIT.DAL.Repositories.Policy.AttendancePolicy
{
    public class AttendancePolicyRepository : IAttendancePolicyRepository
    {
        public async Task<int> CreateAttendancePolicyAsync(AttendancePolicyMaster model)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                // Serialize JSON configs
                string attendanceInputConfigJson = JsonSerializer.Serialize(model.AttendanceInputConfig);
                string escalationConfigJson = JsonSerializer.Serialize(model.EscalationConfig);
                string salaryIntegrationJson = JsonSerializer.Serialize(model.SalaryIntegration);
                string exceptionHandlingJson = JsonSerializer.Serialize(model.ExceptionHandling);

                // Insert main AttendancePolicyMaster record
                var sql = @"
                    INSERT INTO AttendancePolicyMaster
                    (
                        PolicyName, Description, EffectiveFrom, EffectiveTo, IsActive,
                        AttendanceInputConfig, EscalationConfig, SalaryIntegration,
                        ExceptionHandling, AdditionalMetadataJson,
                        CreatedBy, CreatedOn, UpdatedBy, UpdatedOn
                    )
                    VALUES
                    (
                        @PolicyName, @Description, @EffectiveFrom, @EffectiveTo, @IsActive,
                        @AttendanceInputConfig, @EscalationConfig, @SalaryIntegration,
                        @ExceptionHandling, @AdditionalMetadataJson,
                        @CreatedBy, @CreatedOn, @UpdatedBy, @UpdatedOn
                    );
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                var parameters = new DynamicParameters();
                parameters.Add("@PolicyName", model.PolicyName);
                parameters.Add("@Description", model.Description);
                parameters.Add("@EffectiveFrom", model.EffectiveFrom);
                parameters.Add("@EffectiveTo", model.EffectiveTo);
                parameters.Add("@IsActive", model.IsActive);
                parameters.Add("@AttendanceInputConfig", attendanceInputConfigJson);
                parameters.Add("@EscalationConfig", escalationConfigJson);
                parameters.Add("@SalaryIntegration", salaryIntegrationJson);
                parameters.Add("@ExceptionHandling", exceptionHandlingJson);
                parameters.Add("@AdditionalMetadataJson", model.AdditionalMetadataJson);
                parameters.Add("@CreatedBy", model.CreatedBy);
                parameters.Add("@CreatedOn", model.CreatedOn);
                parameters.Add("@UpdatedBy", model.UpdatedBy);
                parameters.Add("@UpdatedOn", model.UpdatedOn);

                int newId = await connection.QuerySingleAsync<int>(sql, parameters);
                Console.WriteLine($"AttendancePolicyMaster inserted with Id: {newId}");

                // Helper method to insert mappings with FK validation
                async Task InsertMapping(string table, List<int> ids, string parentTable, string parentColumn)
                {
                    if (ids != null && ids.Count > 0)
                    {
                        var mappingSql = $"INSERT INTO {table} (AttendancePolicyId, {table.Replace("AttendancePolicy_", "")}Id) VALUES (@PolicyId, @ItemId)";
                        foreach (var id in ids)
                        {
                            if (id <= 0) continue;

                            // Validate ID exists in parent table using correct PK column
                            bool exists = await connection.ExecuteScalarAsync<bool>(
                                $"SELECT CASE WHEN EXISTS (SELECT 1 FROM {parentTable} WHERE {parentColumn}=@Id) THEN 1 ELSE 0 END",
                                new { Id = id }
                            );

                            if (!exists)
                            {
                                Console.WriteLine($"Skipping invalid {parentTable} Id: {id}");
                                continue;
                            }

                            await connection.ExecuteAsync(mappingSql, new { PolicyId = newId, ItemId = id });
                        }
                    }
                }

                // Insert all mappings with correct PK columns
                await InsertMapping("AttendancePolicy_Department", model.DepartmentIds, "Departments", "DepartmentId");
                await InsertMapping("AttendancePolicy_Shift", model.ShiftIds, "Shifts", "Id");
                await InsertMapping("AttendancePolicy_WorkType", model.WorkTypeIds, "WorkTypeMaster", "WorkTypeId");
                await InsertMapping("AttendancePolicy_Location", model.LocationIds, "Locations", "LocationId");
                await InsertMapping("AttendancePolicy_WeekendPolicy", model.WeekendPolicyIds, "WeekendPolicies", "WeekendPolicyId");
                await InsertMapping("AttendancePolicy_WeekendPolicyMapping", model.WeekendPolicyMappingIds, "WeekendPolicyMappings", "WeekendPolicyMappingId");
                await InsertMapping("AttendancePolicy_WorkLocationPolicy", model.WorkLocationPolicyIds, "WorkLocationPolicies", "WorkLocationPolicyId");
                await InsertMapping("AttendancePolicy_GatePassPolicy", model.GatePassPolicyIds, "GatePassPolicies", "GatePassPolicyId");
                await InsertMapping("AttendancePolicy_CompOffRule", model.CompOffRuleIds, "CompOffRules", "CompOffRuleId");
                await InsertMapping("AttendancePolicy_PolicyRuleMapping", model.PolicyRuleMappingIds, "PolicyRuleMappings", "PolicyRuleMappingId");
                await InsertMapping("AttendancePolicy_EmployeePolicyMapping", model.EmployeePolicyMappingIds, "EmployeePolicies", "EmployeePolicyId");

                return newId;
            }
            catch (Exception ex)
            {
                Console.WriteLine("EXCEPTION: " + ex.ToString());
                if (ex.InnerException != null)
                    Console.WriteLine("INNER EXCEPTION: " + ex.InnerException.ToString());
                throw;
            }
        }
    }
}
