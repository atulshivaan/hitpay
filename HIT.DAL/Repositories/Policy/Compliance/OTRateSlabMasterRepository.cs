using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.Compliance;
using HIT.DAL.Models.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy.Compliance
{
    public class OTRateSlabMasterRepository : IOTRateSlabMasterRepository
    {
        public async Task<int> CreateOTRateSlabAsync(OTRateSlabMaster model)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();

                parameters.Add("@ComplianceId", model.ComplianceId);
                parameters.Add("@FromHours", model.FromHours);
                parameters.Add("@ToHours", model.ToHours);
                parameters.Add("@RatePerHour", model.RatePerHour);
                parameters.Add("@RateType", model.RateType);
                parameters.Add("@MultiplierValue", model.MultiplierValue);
                parameters.Add("@GraceMinutesBeforeOT", model.GraceMinutesBeforeOT);
                parameters.Add("@EffectiveFrom", model.EffectiveFrom);
                parameters.Add("@EffectiveTo", model.EffectiveTo);
                parameters.Add("@SpecialAllowancePolicyId", model.SpecialAllowancePolicyId);
                parameters.Add("@BonusPolicyId", model.BonusPolicyId);
                parameters.Add("@CalculationFormula", model.CalculationFormula);
                parameters.Add("@AdditionalMetadataJson", model.AdditionalMetadataJson);
                parameters.Add("@IsEnabled", model.IsEnabled);
                parameters.Add("@Notes", model.Notes);
                parameters.Add("@UserId", model.CreatedBy);
                // SP should return the new OTRateSlabId
                var newId = await connection.QueryFirstOrDefaultAsync<int>(
                    "USP_SaveOTRateSlabMaster",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return newId;
            }
            catch (System.Exception ex)
            {
                throw new System.Exception($"Error inserting OT Rate Slab: {ex.Message}", ex);
            }
        }

        public async Task<(int Id, string Status)> UpdateOTRateSlabAsync(OTRateSlabMaster model)
        {
            using var connection = DbContextHelper.GetConnection();
            var parameters = new DynamicParameters();

            parameters.Add("@OTRateSlabId", model.OTRateSlabId);
            parameters.Add("@ComplianceId", model.ComplianceId);
            parameters.Add("@FromHours", model.FromHours);
            parameters.Add("@ToHours", model.ToHours);
            parameters.Add("@RatePerHour", model.RatePerHour);
            parameters.Add("@RateType", model.RateType);
            parameters.Add("@MultiplierValue", model.MultiplierValue);
            parameters.Add("@GraceMinutesBeforeOT", model.GraceMinutesBeforeOT);
            parameters.Add("@EffectiveFrom", model.EffectiveFrom);
            parameters.Add("@EffectiveTo", model.EffectiveTo);
            parameters.Add("@SpecialAllowancePolicyId", model.SpecialAllowancePolicyId);
            parameters.Add("@BonusPolicyId", model.BonusPolicyId);
            parameters.Add("@CalculationFormula", model.CalculationFormula);
            parameters.Add("@AdditionalMetadataJson", model.AdditionalMetadataJson);
            parameters.Add("@IsEnabled", model.IsEnabled);
            parameters.Add("@Notes", model.Notes);
            parameters.Add("@UserId", model.CreatedBy);

            var result = await connection.QuerySingleAsync<(int Id, string Status)>(
                "USP_SaveOTRateSlabMaster",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        public async Task<IEnumerable<OTRateSlabMaster>> GetAllOTRateSlabsAsync()
        {
            using var connection = DbContextHelper.GetConnection();
            var sql = @"SELECT 
    OTRateSlabId,
    ComplianceId,
    FromHours,
    ToHours,
    RatePerHour,
    RateType,
    MultiplierValue,
    GraceMinutesBeforeOT,
    EffectiveFrom,
    EffectiveTo,
    SpecialAllowancePolicyId,
    BonusPolicyId,
    CalculationFormula,
    AdditionalMetadataJson,
    IsEnabled,
    Notes,
    CreatedBy,
    UpdatedBy
FROM OTRateSlabMaster
ORDER BY CreatedDate DESC";

            return await connection.QueryAsync<OTRateSlabMaster>(sql);
        }

        public async Task<OTRateSlabMaster?> GetOTRateSlabByIdAsync(int id)
        {
            using var connection = DbContextHelper.GetConnection();
            var sql = @"SELECT 
            OTRateSlabId,
            ComplianceId,
            FromHours,
            ToHours,
            RatePerHour,
            RateType,
            MultiplierValue,
            GraceMinutesBeforeOT,
            EffectiveFrom,
            EffectiveTo,
            SpecialAllowancePolicyId,
            BonusPolicyId,
            CalculationFormula,
            AdditionalMetadataJson,
            IsEnabled,
            Notes,
            CreatedBy,
            UpdatedBy
        FROM OTRateSlabMaster
        WHERE OTRateSlabId = @Id";

            return await connection.QueryFirstOrDefaultAsync<OTRateSlabMaster>(sql, new { Id = id });
        }

    }
}
