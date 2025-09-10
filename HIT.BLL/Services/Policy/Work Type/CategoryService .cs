using HIT.BLL.Interfaces.Policy.Work_Type;
using HIT.Common.DTOs.Policy.Work_Type;
using HIT.DAL.Interfaces.Policy.Work_Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Policy.Work_Type
{
    public class CategoryService:ICategoryService
    {
        private readonly ICategoryMasterRepository _repository;
        public CategoryService(ICategoryMasterRepository repository)
        {
            _repository = repository;
        }
        public async Task<CategoryMasterResponse> CreateCategoryAsync(CategoryMasterRequest dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));
            try
            {
                var category = new DAL.Models.CategoryMaster
                {
                    CategoryName = dto.CategoryName,
                    Description = dto.Description,
                    IsActive = dto.IsActive,
                    CreatedBy = dto.CreatedBy,
                    CreatedAt = DateTime.UtcNow
                };
                var newId = await _repository.CreateCategoryAsync(category);

                var response = new CategoryMasterResponse
                {
                    CategoryId = newId,
                    CategoryName = category.CategoryName,
                    Description = category.Description,
                    IsActive = category.IsActive,
                    CreatedBy = category.CreatedBy,
                    CreatedAt = category.CreatedAt
                };
                return response;
            }
            catch (Exception ex)
            {
                // Log exception
                throw new Exception("Error creating category", ex);
            }
        }

    }
}
