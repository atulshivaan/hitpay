using HIT.BLL.Interfaces.Policy.Work_Type;
using HIT.Common.DTOs.Policy.Work_Type;
using HIT.DAL.Interfaces.Policy.Work_Type;
using HIT.DAL.Models.Policy.Work_Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Policy.Work_Type
{
    public class WorkTypeMasterService :IWorkTypeMasterService
    {
        private readonly IWorkTypeMasterRepository _repository;

        public WorkTypeMasterService(IWorkTypeMasterRepository repository)
        {
            _repository = repository;
        }

        public async Task<WorkTypeMasterResponse> CreateWorkTypeAsync(WorkTypeMasterRequest workType)
        {
            if (workType == null)
                throw new ArgumentNullException(nameof(workType), "Work type cannot be null");

            var workTypeModel = new WorkTypeMaster
            {
                WorkTypeName = workType.WorkTypeName,
                Description = workType.Description,
                CategoryId = workType.CategoryId,
                EmploymentTypeId = workType.EmploymentTypeId,
                WorkNatureId = workType.WorkNatureId,
                ShiftId = workType.ShiftId,
                WorkHoursPerDay = workType.WorkHoursPerDay,
                BreakHours = workType.BreakHours,
                OvertimeApplicable = workType.OvertimeApplicable,
                OTRateSlabId = workType.OTRateSlabId,
                WeekendPolicyId = workType.WeekendPolicyId,
                PayScheduleId = workType.PayScheduleId,
                MinWageRate = workType.MinWageRate,
                IsPieceRateApplicable = workType.IsPieceRateApplicable,
                PieceRateFormulaId = workType.PieceRateFormulaId,
                ComplianceGroupId = workType.ComplianceGroupId,
                UnionApplicable = workType.UnionApplicable,
                FactoryActCoverage = workType.FactoryActCoverage,
                PFApplicable = workType.PFApplicable,
                ESIApplicable = workType.ESIApplicable,
                LeavePolicyId = workType.LeavePolicyId,
                IsActive = true,
                CreatedBy = workType.CreatedBy,
                CreatedDate = DateTime.UtcNow
            };

            var newId = await _repository.AddWorkTypeMasterAsync(workTypeModel);

            return new WorkTypeMasterResponse
            {
                WorkTypeId = newId,
                WorkTypeName = workTypeModel.WorkTypeName,
                Description = workTypeModel.Description,
                CategoryId = workTypeModel.CategoryId,
                EmploymentTypeId = workTypeModel.EmploymentTypeId,
                WorkNatureId = workTypeModel.WorkNatureId,
                ShiftId = workTypeModel.ShiftId,
                WorkHoursPerDay = workTypeModel.WorkHoursPerDay,
                BreakHours = workTypeModel.BreakHours,
                OvertimeApplicable = workTypeModel.OvertimeApplicable,
                OTRateSlabId = workTypeModel.OTRateSlabId,
                WeekendPolicyId = workTypeModel.WeekendPolicyId,
                PayScheduleId = workTypeModel.PayScheduleId,
                MinWageRate = workTypeModel.MinWageRate,
                IsPieceRateApplicable = workTypeModel.IsPieceRateApplicable,
                PieceRateFormulaId = workTypeModel.PieceRateFormulaId,
                ComplianceGroupId = workTypeModel.ComplianceGroupId,
                UnionApplicable = workTypeModel.UnionApplicable,
                FactoryActCoverage = workTypeModel.FactoryActCoverage,
                PFApplicable = workTypeModel.PFApplicable,
                ESIApplicable = workTypeModel.ESIApplicable,
                LeavePolicyId = workTypeModel.LeavePolicyId,
                IsActive = workTypeModel.IsActive,
                CreatedBy = workTypeModel.CreatedBy,
                CreatedDate = workTypeModel.CreatedDate
            };
        }
    }
}
