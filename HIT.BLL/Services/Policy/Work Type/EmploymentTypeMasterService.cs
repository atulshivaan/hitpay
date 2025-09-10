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
    public class EmploymentTypeMasterService :IEmploymentTypeMasterService
    {
        private readonly IEmploymentTypeMasterRepository _repository;

        public EmploymentTypeMasterService(IEmploymentTypeMasterRepository repository)
        {
            _repository = repository;
        }

        public async Task<EmploymentTypeMasterResponse> CreateEmploymentTypeAsync(EmploymentTypeMasterRequest dto)
        {
            if(dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }
            try
            {
                var EmployementType = new EmploymentTypeMaster
                {
                    EmploymentTypeName = dto.EmploymentTypeName,
                    Description = dto.Description,
                    IsActive = dto.IsActive,
                    CreatedBy = dto.CreatedBy,
                    CreatedAt = dto.CreatedAt,

                };
                var newId = await _repository.CreateEmploymentTypeAsync(EmployementType);

                var response = new EmploymentTypeMasterResponse
                {
                    EmploymentTypeId = newId,
                    EmploymentTypeName = EmployementType.EmploymentTypeName,
                    Description = EmployementType.Description,
                    IsActive = EmployementType.IsActive,
                    CreatedAt = EmployementType.CreatedAt,
                    CreatedBy = EmployementType.CreatedBy


                };
                return response;


            }
            catch (Exception ex) {
                throw new Exception("Error creating Employment Type", ex);

            }
        }



    }
}
