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
    public class WorkTypeMasterRepository : IWorkTypeMasterRepository
    {
        public async Task<int> AddWorkTypeMasterAsync(WorkTypeMaster workType)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();


                parameters.Add("@WorkTypeName", workType.WorkTypeName);
                parameters.Add("@Description", workType.Description);
                parameters.Add("@CategoryId", workType.CategoryId);
                parameters.Add("@EmploymentTypeId", workType.EmploymentTypeId);
                parameters.Add("@WorkNatureId", workType.WorkNatureId);
                parameters.Add("@ShiftId", workType.ShiftId);
                parameters.Add("@WorkHoursPerDay", workType.WorkHoursPerDay);
                parameters.Add("@BreakHours", workType.BreakHours);
                parameters.Add("@OvertimeApplicable", workType.OvertimeApplicable);
                parameters.Add("@OTRateSlabId", workType.OTRateSlabId);
                parameters.Add("@WeekendPolicyId", workType.WeekendPolicyId);
                parameters.Add("@PayScheduleId", workType.PayScheduleId);
                parameters.Add("@MinWageRate", workType.MinWageRate);
                parameters.Add("@IsPieceRateApplicable", workType.IsPieceRateApplicable);
                parameters.Add("@PieceRateFormulaId", workType.PieceRateFormulaId);
                parameters.Add("@ComplianceGroupId", workType.ComplianceGroupId);
                parameters.Add("@UnionApplicable", workType.UnionApplicable);
                parameters.Add("@FactoryActCoverage", workType.FactoryActCoverage);
                parameters.Add("@PFApplicable", workType.PFApplicable);
                parameters.Add("@ESIApplicable", workType.ESIApplicable);
                parameters.Add("@LeavePolicyId", workType.LeavePolicyId);
                parameters.Add("@IsActive", workType.IsActive);
                parameters.Add("@CreatedBy", workType.CreatedBy);
                parameters.Add("@CreatedDate", DateTime.UtcNow);

                var sql = @"
                   INSERT INTO WorkTypeMaster
                 (
                   WorkTypeName , Description, CategoryId, EmploymentTypeId, WorkNatureId,ShiftId, WorkHoursPerDay, BreakHours,
                     OvertimeApplicable, OTRateSlabId, WeekendPolicyId, PayScheduleId, MinWageRate,  
                        IsPieceRateApplicable, PieceRateFormulaId, ComplianceGroupId, UnionApplicable, FactoryActCoverage,
                        PFApplicable, ESIApplicable, LeavePolicyId, IsActive, CreatedBy, CreatedDate
                    )
                VALUES
                  (
                   @WorkTypeName, @Description, @CategoryId, @EmploymentTypeId, @WorkNatureId, @ShiftId, @WorkHoursPerDay, @BreakHours,
                     @OvertimeApplicable, @OTRateSlabId, @WeekendPolicyId, @PayScheduleId, @MinWageRate,
                        @IsPieceRateApplicable, @PieceRateFormulaId, @ComplianceGroupId, @UnionApplicable, @FactoryActCoverage,
                        @PFApplicable, @ESIApplicable, @LeavePolicyId, @IsActive, @CreatedBy, @CreatedDate

                  )
                 SELECT CAST(SCOPE_IDENTITY() as int);



                ";
                               var newId = await connection.QuerySingleAsync<int>(sql, parameters);
                return newId;
            }
            catch (Exception ex)
            {

                throw new Exception("Error while creating Work Type Adjustment", ex);
            }
        }

    }
}
