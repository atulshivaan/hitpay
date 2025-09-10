using HIT.BLL.Interfaces.Policy.Compliance;
using HIT.Common.DTOs.Policy.Compliance;
using HIT.DAL.Interfaces.Policy.Compliance;
using HIT.DAL.Models.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Policy.Compliance
{
    public class OTRateSlabMasterService : IOTRateSlabMasterService
    {
        private readonly IOTRateSlabMasterRepository _repository;

        public OTRateSlabMasterService(IOTRateSlabMasterRepository repository)
        {
            _repository = repository;
        }

        public async Task<OTRateSlabMasterResponse> CreateOTRateSlabAsync(OTRateSlabMasterRequest dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var model = new OTRateSlabMaster
            {
                ComplianceId = dto.ComplianceId,
                FromHours = dto.FromHours,
                ToHours = dto.ToHours,
                RatePerHour = dto.RatePerHour,
                RateType = dto.RateType,
                MultiplierValue = dto.MultiplierValue,
                GraceMinutesBeforeOT = dto.GraceMinutesBeforeOT,
                EffectiveFrom = dto.EffectiveFrom,
                EffectiveTo = dto.EffectiveTo,
                SpecialAllowancePolicyId = dto.SpecialAllowancePolicyId,
                BonusPolicyId = dto.BonusPolicyId,
                CalculationFormula = dto.CalculationFormula,
                AdditionalMetadataJson = dto.AdditionalMetadataJson,
                IsEnabled = dto.IsEnabled,
                Notes = dto.Notes,
                CreatedBy = dto.CreatedBy
            };

            var newId = await _repository.CreateOTRateSlabAsync(model);

            // Since you don’t have GetOTRateSlabByIdAsync in repo,
            // you’ll have to build response manually from the dto + newId and timestamps (if any)

            var response = new OTRateSlabMasterResponse
            {
                OTRateSlabId = newId,
                ComplianceId = model.ComplianceId,
                FromHours = model.FromHours,
                ToHours = model.ToHours,
                RatePerHour = model.RatePerHour,
                RateType = model.RateType,
                MultiplierValue = model.MultiplierValue,
                GraceMinutesBeforeOT = model.GraceMinutesBeforeOT,
                EffectiveFrom = model.EffectiveFrom,
                EffectiveTo = model.EffectiveTo,
                SpecialAllowancePolicyId = model.SpecialAllowancePolicyId,
                BonusPolicyId = model.BonusPolicyId,
                CalculationFormula = model.CalculationFormula,
                AdditionalMetadataJson = model.AdditionalMetadataJson,
                IsEnabled = model.IsEnabled,
                Notes = model.Notes,
                CreatedBy = model.CreatedBy,
                CreatedOn = DateTime.UtcNow,  // You might want to pass this properly from DB if you can
                UpdatedBy = null,
                UpdatedOn = null
            };

            return response;
        }

        public async Task<OTRateSlabMasterResponse> UpdateOTRateSlabAsync(int id, OTRateSlabMasterRequest dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var model = new OTRateSlabMaster
            {
                OTRateSlabId = id,
                ComplianceId = dto.ComplianceId,
                FromHours = dto.FromHours,
                ToHours = dto.ToHours,
                RatePerHour = dto.RatePerHour,
                RateType = dto.RateType,
                MultiplierValue = dto.MultiplierValue,
                GraceMinutesBeforeOT = dto.GraceMinutesBeforeOT,
                EffectiveFrom = dto.EffectiveFrom,
                EffectiveTo = dto.EffectiveTo,
                SpecialAllowancePolicyId = dto.SpecialAllowancePolicyId,
                BonusPolicyId = dto.BonusPolicyId,
                CalculationFormula = dto.CalculationFormula,
                AdditionalMetadataJson = dto.AdditionalMetadataJson,
                IsEnabled = dto.IsEnabled,
                Notes = dto.Notes,
                CreatedBy = dto.CreatedBy
            };

            var (dbId, status) = await _repository.UpdateOTRateSlabAsync(model);

            if (status == "NOT_FOUND")
                return null;

            return new OTRateSlabMasterResponse
            {
                OTRateSlabId = dbId,
                ComplianceId = model.ComplianceId,
                FromHours = model.FromHours,
                ToHours = model.ToHours,
                RatePerHour = model.RatePerHour,
                RateType = model.RateType,
                MultiplierValue = model.MultiplierValue,
                GraceMinutesBeforeOT = model.GraceMinutesBeforeOT,
                EffectiveFrom = model.EffectiveFrom,
                EffectiveTo = model.EffectiveTo,
                SpecialAllowancePolicyId = model.SpecialAllowancePolicyId,
                BonusPolicyId = model.BonusPolicyId,
                CalculationFormula = model.CalculationFormula,
                AdditionalMetadataJson = model.AdditionalMetadataJson,
                IsEnabled = model.IsEnabled,
                Notes = model.Notes,
                UpdatedBy = model.UpdatedBy,
                UpdatedOn = DateTime.UtcNow
            };
        }

        public async Task<IEnumerable<OTRateSlabMasterResponse>> GetAllOTRateSlabsAsync()
        {
            var slabs = await _repository.GetAllOTRateSlabsAsync();
            return slabs.Select(MapToResponse).ToList();
        }

        public async Task<OTRateSlabMasterResponse?> GetOTRateSlabByIdAsync(int id)
        {
            var slab = await _repository.GetOTRateSlabByIdAsync(id);
            return slab == null ? null : MapToResponse(slab);
        }

        private OTRateSlabMasterResponse MapToResponse(OTRateSlabMaster model)
        {
            return new OTRateSlabMasterResponse
            {
                OTRateSlabId = model.OTRateSlabId,
                ComplianceId = model.ComplianceId,
                FromHours = model.FromHours,
                ToHours = model.ToHours,
                RatePerHour = model.RatePerHour,
                RateType = model.RateType,
                MultiplierValue = model.MultiplierValue,
                GraceMinutesBeforeOT = model.GraceMinutesBeforeOT,
                EffectiveFrom = model.EffectiveFrom,
                EffectiveTo = model.EffectiveTo,
                SpecialAllowancePolicyId = model.SpecialAllowancePolicyId,
                BonusPolicyId = model.BonusPolicyId,
                CalculationFormula = model.CalculationFormula,
                AdditionalMetadataJson = model.AdditionalMetadataJson,
                IsEnabled = model.IsEnabled,
                Notes = model.Notes,
                CreatedBy = model.CreatedBy,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = model.UpdatedBy,
                UpdatedOn = DateTime.UtcNow
            };
        }


    }
}
