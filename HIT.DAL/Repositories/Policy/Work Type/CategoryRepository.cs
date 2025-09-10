using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.Work_Type;
using HIT.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy.Work_Type
{
    public class CategoryRepository : ICategoryMasterRepository
    {
        public async Task<int> CreateCategoryAsync(CategoryMaster category)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@CategoryName", category.CategoryName);
                parameters.Add("@Description", category.Description);
                parameters.Add("@IsActive", category.IsActive);
                parameters.Add("@CreatedBy", category.CreatedBy);
                parameters.Add("@CreatedDate", DateTime.UtcNow);
                var sql = @"
                    INSERT INTO CategoryMaster (CategoryName, Description, IsActive, CreatedBy, CreatedDate)
                    VALUES (@CategoryName, @Description, @IsActive, @CreatedBy, @CreatedDate);
                    SELECT CAST(SCOPE_IDENTITY() as int);";
                var newId = await connection.QuerySingleAsync<int>(sql, parameters);
                return newId;
            }
            catch (Exception ex)
            {
                // Log exception
                throw new Exception("Error creating category", ex);
            }
        }
    }
}
