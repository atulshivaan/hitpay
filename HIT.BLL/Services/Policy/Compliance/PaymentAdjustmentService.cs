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
    public class PaymentAdjustmentService :IPaymentAdjustmentService
    {
        private readonly IPaymentAdjustmentRepository _repository;

        public PaymentAdjustmentService(IPaymentAdjustmentRepository repository)
        {
            _repository = repository;
        }


        public Task<PaymentAdjustmentResponse> CreatePaymentAdjustmentAsync(PaymentAdjustmentRequest dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));
            var model = new PaymentAdjustmentMaster
            {
                PaymentType = dto.PaymentType,
                ComplianceId = dto.ComplianceId,
                OTRateSlabId = dto.OTRateSlabId,
                SalaryId = dto.SalaryId,
                MaxAllowedAmount = dto.MaxAllowedAmount,
                IsActive = dto.IsActive,
                IsUserSelectable = dto.IsUserSelectable,
                Description = dto.Description,
                CalculationFormula = dto.CalculationFormula,
                AdditionalMetadataJson = dto.AdditionalMetadataJson,
                ExecutionOrder = dto.ExecutionOrder,
                PaymentCalculationType = dto.PaymentCalculationType,
                IsTaxable = dto.IsTaxable,
                IsRecurring = dto.IsRecurring,
                EffectiveFrom = dto.EffectiveFrom,
                EffectiveTo = dto.EffectiveTo,
                LinkedPaymentAdjustmentId = dto.LinkedPaymentAdjustmentId,
                CreatedBy = dto.CreatedBy

            };
            var newId = _repository.CreatePaymentAdjustmentAsync(model).Result;
            // Build response manually from the model + newId and timestamps (if any)
            var response = new PaymentAdjustmentResponse
            {
                PaymentAdjustmentId = newId,
                PaymentType = model.PaymentType,
                ComplianceId = model.ComplianceId,
                OTRateSlabId = model.OTRateSlabId,
                SalaryId = model.SalaryId,
                MaxAllowedAmount = model.MaxAllowedAmount,
                IsActive = model.IsActive,
                IsUserSelectable = model.IsUserSelectable,
                Description = model.Description,
                CalculationFormula = model.CalculationFormula,
                AdditionalMetadataJson = model.AdditionalMetadataJson,
                ExecutionOrder = model.ExecutionOrder,
                PaymentCalculationType = model.PaymentCalculationType,
                IsTaxable = model.IsTaxable,
                IsRecurring = model.IsRecurring,
                EffectiveFrom = model.EffectiveFrom,
                EffectiveTo = model.EffectiveTo,
                LinkedPaymentAdjustmentId = model.LinkedPaymentAdjustmentId
            };
            return Task.FromResult(response);
        }

        public  async Task<PaymentAdjustmentResponse> UpdatePaymentAdjustmentAsync(int id, PaymentAdjustmentRequest dto)
        {
                       if (dto == null)
                throw new ArgumentNullException(nameof(dto));
            var model = new PaymentAdjustmentMaster
            {
                PaymentAdjustmentId = id,
                PaymentType = dto.PaymentType,
                ComplianceId = dto.ComplianceId,
                OTRateSlabId = dto.OTRateSlabId,
                SalaryId = dto.SalaryId,
                MaxAllowedAmount = dto.MaxAllowedAmount,
                IsActive = dto.IsActive,
                IsUserSelectable = dto.IsUserSelectable,
                Description = dto.Description,
                CalculationFormula = dto.CalculationFormula,
                AdditionalMetadataJson = dto.AdditionalMetadataJson,
                ExecutionOrder = dto.ExecutionOrder,
                PaymentCalculationType = dto.PaymentCalculationType,
                IsTaxable = dto.IsTaxable,
                IsRecurring = dto.IsRecurring,
                EffectiveFrom = dto.EffectiveFrom,
                EffectiveTo = dto.EffectiveTo,
                LinkedPaymentAdjustmentId = dto.LinkedPaymentAdjustmentId,
                UpdatedBy = dto.UpdatedBy
            };
            var (updatedId, status) = await _repository.UpdatePaymentAdjustmentAsync(model);
            if (status != "Success" && status != "Updated")
            {
                throw new Exception($"Error updating payment adjustment. Repo returned status: {status}");
            }


            var response = new PaymentAdjustmentResponse
            {
                PaymentAdjustmentId = updatedId,
                PaymentType = model.PaymentType,
                ComplianceId = model.ComplianceId,
                OTRateSlabId = model.OTRateSlabId,
                SalaryId = model.SalaryId,
                MaxAllowedAmount = model.MaxAllowedAmount,
                IsActive = model.IsActive,
                IsUserSelectable = model.IsUserSelectable,
                Description = model.Description,
                CalculationFormula = model.CalculationFormula,
                AdditionalMetadataJson = model.AdditionalMetadataJson,
                ExecutionOrder = model.ExecutionOrder,
                PaymentCalculationType = model.PaymentCalculationType,
                IsTaxable = model.IsTaxable,
                IsRecurring = model.IsRecurring,
                EffectiveFrom = model.EffectiveFrom,
                EffectiveTo = model.EffectiveTo,
                LinkedPaymentAdjustmentId = model.LinkedPaymentAdjustmentId
            };

            return response;
        }



        public async Task<IEnumerable<PaymentAdjustmentResponse>> GetAllPaymentAdjustmentAsync()
        {
            var paymentsadjustment = await _repository.GetAllPaymentAdjustmentAsync();
            return paymentsadjustment.Select(MapToResponse).ToList();
        }

        public async Task<PaymentAdjustmentResponse> GetPaymentAdjustmentByIdAsync(int id)
        {
            var paymentadjustment = await _repository.GetPaymentAdjustmentByIdAsync(id);
            return paymentadjustment == null ? null : MapToResponse(paymentadjustment);
        }




        private PaymentAdjustmentResponse MapToResponse(PaymentAdjustmentMaster model)
        {
            return new PaymentAdjustmentResponse
            {
                PaymentAdjustmentId = model.PaymentAdjustmentId,
                PaymentType = model.PaymentType,
                ComplianceId = model.ComplianceId,
                OTRateSlabId = model.OTRateSlabId,
                SalaryId = model.SalaryId,
                MaxAllowedAmount = model.MaxAllowedAmount,
                IsActive = model.IsActive,
                IsUserSelectable = model.IsUserSelectable,
                Description = model.Description,
                CalculationFormula = model.CalculationFormula,
                AdditionalMetadataJson = model.AdditionalMetadataJson,
                ExecutionOrder = model.ExecutionOrder,
                PaymentCalculationType = model.PaymentCalculationType,
                IsTaxable = model.IsTaxable,
                IsRecurring = model.IsRecurring,
                EffectiveFrom = model.EffectiveFrom,
                EffectiveTo = model.EffectiveTo,
                LinkedPaymentAdjustmentId = model.LinkedPaymentAdjustmentId,
                CreatedBy = model.CreatedBy,
                CreatedDate = DateTime.UtcNow,
                UpdatedBy = model.UpdatedBy,
                UpdatedDate = DateTime.UtcNow
            };
        }
    }
}
