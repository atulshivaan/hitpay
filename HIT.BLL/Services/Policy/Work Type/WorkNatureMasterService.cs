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
    public class WorkNatureMasterService :IWorkNatureMasterService
    {
        private readonly IWorkNatureMasterRepository _repository;
        public WorkNatureMasterService(IWorkNatureMasterRepository repository)
        {
            _repository = repository;
        }
        public async Task<WorkNatureMasterResponse> CreateWorkNatureAsync(WorkNatureMasterRequest dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));
            try
            {
                var workNature = new WorkNatureMaster
                {
                    WorkNatureName = dto.WorkNatureName,
                    Description = dto.Description,
                    IsActive = dto.IsActive,
                    CreatedBy = dto.CreatedBy,
                    CreatedDate = DateTime.UtcNow
                };
                var newId = await _repository.CreateWorkNatureAsync(workNature);
                var response = new WorkNatureMasterResponse
                {
                    WorkNatureId = newId,
                    WorkNatureName = workNature.WorkNatureName,
                    Description = workNature.Description,
                    IsActive = workNature.IsActive,
                    CreatedBy = workNature.CreatedBy,
                    CreatedDate = workNature.CreatedDate
                };
                return response;
            }
            catch (Exception ex)
            {
                // Log exception
                throw new Exception("Error creating work nature", ex);
            }
        } 
    }
}
