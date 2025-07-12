using HIT.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.DAL.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace HIT.DAL.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly IDbConnection _db;

        public DepartmentRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<int> CreateAsync(Department dept)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Name", dept.Name, DbType.String, size: 100);
                parameters.Add("@Description", dept.Description, DbType.String);
                parameters.Add("@AdminUserId", dept.AdminUserId, DbType.Int32);
                parameters.Add("@NewDepartmentId", dbType: DbType.Int32, direction: ParameterDirection.Output);

                await _db.ExecuteAsync("usp_CreateDepartment", parameters, commandType: CommandType.StoredProcedure);

                return parameters.Get<int>("@NewDepartmentId");
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL error while creating department: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while creating department: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(int id, Department dept)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id, DbType.Int32);
                parameters.Add("@Name", dept.Name, DbType.String, size: 100);
                parameters.Add("@Description", dept.Description, DbType.String);

                var rowsAffected = await _db.ExecuteAsync("usp_UpdateDepartment", parameters, commandType: CommandType.StoredProcedure);
                return rowsAffected > 0;
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL error while updating department: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while updating department: {ex.Message}");
                throw;
            }
        }


        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id, DbType.Int32);

                var rowsAffected = await _db.ExecuteAsync("usp_DeleteDepartment", parameters, commandType: CommandType.StoredProcedure);
                return rowsAffected > 0;
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL error while deleting department: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while deleting department: {ex.Message}");
                throw;
            }
        }

        public async Task<Department?> GetByIdAsync(int id)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id, DbType.Int32);

                return await _db.QueryFirstOrDefaultAsync<Department>(
                    "usp_GetDepartmentById",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL error while fetching department by ID: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while fetching department by ID: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Department>> GetAllAsync()
        {
            try
            {
                var result = await _db.QueryAsync<Department>(
                    "usp_GetAllDepartments",
                    commandType: CommandType.StoredProcedure
                );

                return result.ToList();
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL error while fetching all departments: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while fetching all departments: {ex.Message}");
                throw;
            }
        }

        public async Task<int[]> BulkInsertAsync(List<Department> departments)
        {
            try
            {
                var table = new DataTable();
                table.Columns.Add("Name", typeof(string));
                table.Columns.Add("Description", typeof(string));
                table.Columns.Add("AdminUserId", typeof(int));

                foreach (var dept in departments)
                {
                    table.Rows.Add(dept.Name?.Trim(), dept.Description, dept.AdminUserId);
                }

                var parameters = new DynamicParameters();
                parameters.Add("@Departments", table.AsTableValuedParameter("DepartmentTVP"));

                var insertedIds = (await _db.QueryAsync<int>(
                    "usp_BulkInsertDepartments",
                    parameters,
                    commandType: CommandType.StoredProcedure)).ToArray();

                return insertedIds;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Bulk insert failed: {ex.Message}");
                throw;
            }
        }
        public async Task<Department?> GetByNameAsync(string name)
        {
            string query = "SELECT * FROM Departments WHERE Name = @Name";
            return await _db.QueryFirstOrDefaultAsync<Department>(query, new { Name = name });
        }


    }
}
