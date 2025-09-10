using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.LatePolicy;
using HIT.DAL.Models.Policy.Attendance;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy.LatePolicy
{
    public class LatePolicyRepository : ILatePolicyRepository
    {
        public async Task<int> CreateLatePolicyAsync(LatePolicyMaster latePolicy)
        {
            using var connection = DbContextHelper.GetConnection();
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                // ✅ Ensure safe SQL dates
                if (latePolicy.EffectiveFrom < (DateTime)SqlDateTime.MinValue)
                    latePolicy.EffectiveFrom = DateTime.Now;
                if (latePolicy.EffectiveTo < (DateTime)SqlDateTime.MinValue)
                    latePolicy.EffectiveTo = DateTime.Now;

                // ✅ Default CreatedDate if not provided
                if (latePolicy.CreatedOn == default)
                    latePolicy.CreatedOn = DateTime.Now;

                var sql = @"
                    INSERT INTO LatePolicyMaster
                    (
                        PolicyName, Description, EffectiveFrom, EffectiveTo, IsActive,
                        GraceMinutesPerDay, MaxGraceOccurrences, LateThresholdMinutes, MaxLateAllowedPerMonth,
                        DeductHalfDay, DeductFullDay, DeductionAmount, DeductionType,
                        AutoAdjustWithLeave, AllowCompOffAdjustment, LeaveAdjustmentPriority,
                        EscalationLevel, NotifyManager, NotifyHR, NotifyPayroll,
                        AllowWorkFromHomeAdjustment, AllowShiftSwap,
                        CreatedBy, CreatedOn
                    )
                    VALUES
                    (
                        @PolicyName, @Description, @EffectiveFrom, @EffectiveTo, @IsActive,
                        @GraceMinutesPerDay, @MaxGraceOccurrences, @LateThresholdMinutes, @MaxLateAllowedPerMonth,
                        @DeductHalfDay, @DeductFullDay, @DeductionAmount, @DeductionType,
                        @AutoAdjustWithLeave, @AllowCompOffAdjustment, @LeaveAdjustmentPriority,
                        @EscalationLevel, @NotifyManager, @NotifyHR, @NotifyPayroll,
                        @AllowWorkFromHomeAdjustment, @AllowShiftSwap,
                        @CreatedBy, @CreatedOn
                    );
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                var newPolicyId = await connection.QuerySingleAsync<int>(
                    sql, latePolicy, transaction: transaction
                );

                // Helper for bulk insert
                async Task BulkInsertAsync<T>(
                    string tableName,
                    string[] columns,
                    IEnumerable<T> items,
                    Func<T, object[]> valuesSelector)
                {
                    if (items == null) return;

                    var table = new DataTable();
                    foreach (var col in columns)
                        table.Columns.Add(col);

                    foreach (var item in items)
                        table.Rows.Add(valuesSelector(item));

                    if (table.Rows.Count > 0)
                    {
                        using var bulkCopy = new SqlBulkCopy(
                            (SqlConnection)connection,
                            SqlBulkCopyOptions.Default,
                            (SqlTransaction)transaction)
                        {
                            DestinationTableName = $"dbo.{tableName}"
                        };

                        foreach (var col in columns)
                            bulkCopy.ColumnMappings.Add(col, col);

                        await bulkCopy.WriteToServerAsync(table);
                    }
                }

                // Child mappings
                await BulkInsertAsync(
                    "LatePolicyWorkType",
                    new[] { "LatePolicyId", "WorkTypeId" },
                    latePolicy.WorkTypes,
                    wt => new object[] { newPolicyId, wt.WorkTypeId });

                await BulkInsertAsync(
                    "LatePolicyShift",
                    new[] { "LatePolicyId", "ShiftId" },
                    latePolicy.Shifts,
                    s => new object[] { newPolicyId, s.ShiftId });

                await BulkInsertAsync(
                    "LatePolicyDepartment",
                    new[] { "LatePolicyId", "DepartmentId" },
                    latePolicy.Departments,
                    d => new object[] { newPolicyId, d.DepartmentId });

                await BulkInsertAsync(
                    "LatePolicyLocation",
                    new[] { "LatePolicyId", "WorkLocationId" },
                    latePolicy.Locations,
                    l => new object[] { newPolicyId, l.WorkLocationId });

                // Commit transaction
                transaction.Commit();
                return newPolicyId;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new Exception($"Error creating Late Policy: {ex.Message}", ex);
            }
        }
    }
}
