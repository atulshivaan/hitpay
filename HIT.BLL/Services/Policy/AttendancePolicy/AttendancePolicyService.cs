using HIT.BLL.Interfaces.Policy.AttendancePolicy;
using HIT.Common.DTOs.Policy.AttendancePolicy;
using HIT.DAL.Interfaces.Policy.AttendancePolicy;
using HIT.DAL.Models.Policy.AttendancePolicyMaster;
using System;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Policy.AttendancePolicy
{
    public class AttendancePolicyService : IAttendancePolicyService
    {
        private readonly IAttendancePolicyRepository _repository;

        public AttendancePolicyService(IAttendancePolicyRepository repository)
        {
            _repository = repository;
        }

        public async Task<AttendancePolicyResponse> CreateAttendencePolicyAsync(AttendancePolicyRequest dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            // Map DTO to domain model
            var model = new AttendancePolicyMaster
            {
                PolicyName = dto.PolicyName,
                Description = dto.Description,
                IsActive = dto.IsActive,
                CreatedBy = dto.CreatedBy,
                UpdatedBy = dto.CreatedBy,
                CreatedOn = DateTime.Now,
                UpdatedOn = DateTime.Now,
                EffectiveFrom = dto.EffectiveFrom,
                EffectiveTo = dto.EffectiveTo,

                // Configs (if sent in DTO)
                AttendanceInputConfig = dto.AttendanceInputConfig ?? new AttendanceInputConfig(),
                EscalationConfig = dto.EscalationConfig ?? new EscalationConfig(),
                SalaryIntegration = dto.SalaryIntegration ?? new SalaryIntegrationConfig(),
                ExceptionHandling = dto.ExceptionHandling ?? new ExceptionHandlingConfig(),

                // Mappings (IDs)
                ShiftIds = dto.ShiftIds ?? new(),
                WorkTypeIds = dto.WorkTypeIds ?? new(),
                DepartmentIds = dto.DepartmentIds ?? new(),
                LocationIds = dto.LocationIds ?? new(),
                LatePolicyIds = dto.LatePolicyIds ?? new(),
                OTPolicyIds = dto.OTPolicyIds ?? new(),
                OTRateSlabIds = dto.OTRateSlabIds ?? new(),
                BonusPolicyIds = dto.BonusPolicyIds ?? new(),
                SpecialAllowancePolicyIds = dto.SpecialAllowancePolicyIds ?? new(),
                HolidayListIds = dto.HolidayListIds ?? new(),
                LeaveTypeIds = dto.LeaveTypeIds ?? new(),
                ComplianceIds = dto.ComplianceIds ?? new(),
                ComplianceRuleIds = dto.ComplianceRuleIds ?? new(),
                WeekendPolicyIds = dto.WeekendPolicyIds ?? new(),
                WeekendPolicyMappingIds = dto.WeekendPolicyMappingIds ?? new(),
                WorkLocationPolicyIds = dto.WorkLocationPolicyIds ?? new(),
                GatePassPolicyIds = dto.GatePassPolicyIds ?? new(),
                CompOffRuleIds = dto.CompOffRuleIds ?? new(),
                PolicyRuleMappingIds = dto.PolicyRuleMappingIds ?? new(),
                EmployeePolicyMappingIds = dto.EmployeePolicyMappingIds ?? new(),

                AdditionalMetadataJson = dto.AdditionalMetadataJson ?? "{}"
            };

            // Call repository
            var newId = await _repository.CreateAttendancePolicyAsync(model);

            // Build response
            var response = new AttendancePolicyResponse
            {
                AttendancePolicyId = newId,
                PolicyName = model.PolicyName,
                Description = model.Description,
                IsActive = model.IsActive,
                CreatedBy = model.CreatedBy,
                EffectiveFrom = model.EffectiveFrom,
                EffectiveTo = model.EffectiveTo,
                AttendanceInputConfig = model.AttendanceInputConfig,
                EscalationConfig = model.EscalationConfig,
                SalaryIntegration = model.SalaryIntegration,
                ExceptionHandling = model.ExceptionHandling,
                ShiftIds = model.ShiftIds,
                WorkTypeIds = model.WorkTypeIds,
                DepartmentIds = model.DepartmentIds,
                LocationIds = model.LocationIds
                // Add other mapping IDs to response if needed
            };

            return response;
        }
    }
}
