using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using System.Data;


namespace HIT.DAL.Repositories
{
    public class WorkLocationRepository : IWorkLocationRepository
    {
        private readonly IDbConnection _db;

        public WorkLocationRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<int> CreateAsync(WorkLocation location)
        {
            var sql = @"
            INSERT INTO WorkLocations 
            (Name, AddressLine1, AddressLine2, State, City, PinCode, CompanyId, CreatedAt, CreatedBy)
            VALUES (@Name, @AddressLine1, @AddressLine2, @State, @City, @PinCode, @CompanyId, @CreatedAt, @CreatedBy);
            SELECT CAST(SCOPE_IDENTITY() as int)";
            return await _db.ExecuteScalarAsync<int>(sql, location);
        }

        public async Task<bool> UpdateAsync(int id, WorkLocation location)
        {
            var sql = @"
            UPDATE WorkLocations SET
                Name = @Name,
                AddressLine1 = @AddressLine1,
                AddressLine2 = @AddressLine2,
                State = @State,
                City = @City,
                PinCode = @PinCode,
                UpdatedAt = @UpdatedAt,
                UpdatedBy = @UpdatedBy
            WHERE Id = @Id AND CompanyId = @CompanyId"; // ✅ company filter
            return await _db.ExecuteAsync(sql, new
            {
                location.Name,
                location.AddressLine1,
                location.AddressLine2,
                location.State,
                location.City,
                location.PinCode,
                location.UpdatedAt,
                location.UpdatedBy,
                location.CompanyId,
                Id = id
            }) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _db.ExecuteAsync("DELETE FROM WorkLocations WHERE Id = @id", new { id }) > 0;
        }

        public async Task<WorkLocation?> GetByIdAsync(int id)
        {
            return await _db.QueryFirstOrDefaultAsync<WorkLocation>("SELECT * FROM WorkLocations WHERE Id = @id", new { id });
        }

        public async Task<List<WorkLocation>> GetAllAsync(int companyId)
        {
            var result = await _db.QueryAsync<WorkLocation>("SELECT * FROM WorkLocations WHERE CompanyId = @CompanyId", new { CompanyId = companyId });
            return result.ToList();
        }

        public async Task<WorkLocation?> GetDuplicateAsync(WorkLocation location)
        {
            var sql = @"SELECT TOP 1 * FROM WorkLocations 
                    WHERE LOWER(Name) = LOWER(@Name) 
                      AND City = @City 
                      AND PinCode = @PinCode
                      AND CompanyId = @CompanyId"; // ✅ company filter
            return await _db.QueryFirstOrDefaultAsync<WorkLocation>(sql, location);
        }

        public async Task<WorkLocation?> GetByNameAsync(string name, int companyId)
        {
            string query = "SELECT * FROM WorkLocations WHERE Name = @Name AND CompanyId = @CompanyId";
            return await _db.QueryFirstOrDefaultAsync<WorkLocation>(query, new { Name = name, CompanyId = companyId });
        }
    }
}
