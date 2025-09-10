using HIT.BLL.Interfaces.Policy.Late_Policy;
using HIT.Common.DTOs.Policy.LatePolicy;
using HIT.DAL.Interfaces.Policy.LatePolicy;
using HIT.DAL.Models.Policy.Attendance;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Policy.LatePolicy
{
    public class LatePolicyService : ILatePolicyService
    {
        private readonly ILatePolicyRepository _repository;

        public LatePolicyService(ILatePolicyRepository repository)
        {
            _repository = repository;
        }

        public async Task<LatePolicyMasterResponse> CreateLatePolicyAsync(LatePolicyMasterRequest latePolicy)
        {
            if (latePolicy == null)
                throw new ArgumentNullException(nameof(latePolicy));

            var model = new LatePolicyMaster
            {
                PolicyName = latePolicy.PolicyName,
                Description = latePolicy.Description,
                EffectiveFrom = latePolicy.EffectiveFrom,
                EffectiveTo = latePolicy.EffectiveTo,
                IsActive = latePolicy.IsActive,
                GraceMinutesPerDay = latePolicy.GraceMinutesPerDay,
                MaxGraceOccurrences = latePolicy.MaxGraceOccurrences,
                LateThresholdMinutes = latePolicy.LateThresholdMinutes,
                MaxLateAllowedPerMonth = latePolicy.MaxLateAllowedPerMonth,
                DeductHalfDay = latePolicy.DeductHalfDay,
                DeductFullDay = latePolicy.DeductFullDay,
                DeductionAmount = latePolicy.DeductionAmount,
                DeductionType = latePolicy.DeductionType,
                AutoAdjustWithLeave = latePolicy.AutoAdjustWithLeave,
                AllowCompOffAdjustment = latePolicy.AllowCompOffAdjustment,
                LeaveAdjustmentPriority = latePolicy.LeaveAdjustmentPriority,
                EscalationLevel = latePolicy.EscalationLevel,
                NotifyManager = latePolicy.NotifyManager,
                NotifyHR = latePolicy.NotifyHR,
                NotifyPayroll = latePolicy.NotifyPayroll,
                AllowWorkFromHomeAdjustment = latePolicy.AllowWorkFromHomeAdjustment,
                AllowShiftSwap = latePolicy.AllowShiftSwap,
                CreatedBy = latePolicy.CreatedBy,  // ✅ Default if null
                CreatedOn = DateTime.Now,                   // ✅ Always set

                WorkTypes = latePolicy.WorkTypeIds?.Select(id => new LatePolicyWorkType { WorkTypeId = id }).ToList(),
                Shifts = latePolicy.ShiftIds?.Select(id => new LatePolicyShift { ShiftId = id }).ToList(),
                Departments = latePolicy.DepartmentIds?.Select(id => new LatePolicyDepartment { DepartmentId = id }).ToList(),
                Locations = latePolicy.LocationIds?.Select(id => new LatePolicyLocation { WorkLocationId = id }).ToList()
            };

            var newPolicyId = await _repository.CreateLatePolicyAsync(model);

            return new LatePolicyMasterResponse
            {
                LatePolicyId = newPolicyId,
                PolicyName = latePolicy.PolicyName,
                Description = latePolicy.Description,
                IsActive = latePolicy.IsActive,
                EffectiveFrom = latePolicy.EffectiveFrom,
                EffectiveTo = latePolicy.EffectiveTo,
                GraceMinutesPerDay = latePolicy.GraceMinutesPerDay,
                MaxGraceOccurrences = latePolicy.MaxGraceOccurrences,
                LateThresholdMinutes = latePolicy.LateThresholdMinutes,
                MaxLateAllowedPerMonth = latePolicy.MaxLateAllowedPerMonth,
                DeductHalfDay = latePolicy.DeductHalfDay,
                DeductFullDay = latePolicy.DeductFullDay,
                DeductionAmount = latePolicy.DeductionAmount,
                DeductionType = latePolicy.DeductionType,
                EscalationLevel = latePolicy.EscalationLevel,
                NotifyManager = latePolicy.NotifyManager,
                NotifyHR = latePolicy.NotifyHR,
                NotifyPayroll = latePolicy.NotifyPayroll,
                AllowWorkFromHomeAdjustment = latePolicy.AllowWorkFromHomeAdjustment,
                AllowShiftSwap = latePolicy.AllowShiftSwap,

                WorkTypes = latePolicy.WorkTypeIds?.Select(id => id.ToString()).ToList() ?? new(),
                Shifts = latePolicy.ShiftIds?.Select(id => id.ToString()).ToList() ?? new(),
                Departments = latePolicy.DepartmentIds?.Select(id => id.ToString()).ToList() ?? new(),
                Locations = latePolicy.LocationIds?.Select(id => id.ToString()).ToList() ?? new()
            };
        }
    }
}
