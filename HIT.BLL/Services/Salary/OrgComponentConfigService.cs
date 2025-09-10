using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.BLL.Interfaces.Salary;
using HIT.Common.DTOs.Salary;
using HIT.DAL.Interfaces.Salary;
using HIT.DAL.Models.Salary;

namespace HIT.BLL.Services.Salary
{
    public class OrgComponentConfigService : IOrgComponentConfigService
    {
        private readonly IOrgComponentConfigRepository _repository;

        public OrgComponentConfigService(IOrgComponentConfigRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<OrgComponentConfigDto>> GetAllComponentsAsync(int orgId)
        {
            var entities = await _repository.GetComponentConfigsByOrgAsync(orgId);
            return entities.Select(e => new OrgComponentConfigDto
            {
                ComponentConfigId = e.ComponentConfigId,
                OrgId = e.OrgId,
                ComponentName = e.ComponentName,
                IsEnabled = e.IsEnabled,
                CalculationType = e.CalculationType,
                PercentageValue = e.PercentageValue,
                FixedAmount = e.FixedAmount
            });
        }

        public async Task<List<OrgComponentConfigDto>> UpdateComponentConfigAsync(List<OrgComponentConfigDto> components)
        {
            var entities = components.Select(dto => new OrgComponentConfig
            {
                ComponentConfigId = dto.ComponentConfigId,
                OrgId = dto.OrgId,
                ComponentName = dto.ComponentName,
                IsEnabled = dto.IsEnabled,
                CalculationType = dto.CalculationType,
                PercentageValue = dto.PercentageValue,
                FixedAmount = dto.FixedAmount
            }).ToList();

            var isSaved = await _repository.BulkUpsertComponentConfigsAsync(entities);

            if (!isSaved)
                return new List<OrgComponentConfigDto>(); // Return empty if save failed

            // 🔁 Convert back to DTOs for return
            return entities.Select(e => new OrgComponentConfigDto
            {
                ComponentConfigId = e.ComponentConfigId,
                OrgId = e.OrgId,
                ComponentName = e.ComponentName,
                IsEnabled = e.IsEnabled,
                CalculationType = e.CalculationType,
                PercentageValue = e.PercentageValue,
                FixedAmount = e.FixedAmount
            }).ToList();
        }

        public async Task<OrgComponentConfigDto> GetComponentByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return null;

            return MapToDto(entity);
        }

        public async Task<OrgComponentConfigDto> UpdateComponentByIdAsync(int id, OrgComponentConfigDto dto)
        {
            var entity = new OrgComponentConfig
            {
                ComponentConfigId = id,
                OrgId = dto.OrgId,
                ComponentName = dto.ComponentName,
                IsEnabled = dto.IsEnabled,
                CalculationType = dto.CalculationType,
                PercentageValue = dto.PercentageValue,
                FixedAmount = dto.FixedAmount
            };

            var updatedEntity = await _repository.UpdateByIdAsync(id, entity);
            return MapToDto(updatedEntity);
        }

        public async Task<bool> DeleteComponentByIdAsync(int id)
        {
            return await _repository.DeleteByIdAsync(id);
        }

        private OrgComponentConfigDto MapToDto(OrgComponentConfig entity)
        {
            return new OrgComponentConfigDto
            {
                ComponentConfigId = entity.ComponentConfigId,
                OrgId = entity.OrgId,
                ComponentName = entity.ComponentName,
                IsEnabled = entity.IsEnabled,
                CalculationType = entity.CalculationType,
                PercentageValue = entity.PercentageValue,
                FixedAmount = entity.FixedAmount
            };
        }


    }
}
