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
    public class DesignationRepository : IDesignationRepository
    {
        private readonly IDbConnection _db;

        public DesignationRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<int> CreateAsync(Designation d)
        {
            var sql = @"INSERT INTO Designations (Title, Level)
                        VALUES (@Title, @Level);
                        SELECT CAST(SCOPE_IDENTITY() as int)";
            return await _db.ExecuteScalarAsync<int>(sql, d);
        }

        public async Task<bool> UpdateAsync(int id, Designation d)
        {
            var sql = "UPDATE Designations SET Title = @Title, Level = @Level WHERE Id = @Id";
            return await _db.ExecuteAsync(sql, new { d.Title, d.Level, Id = id }) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _db.ExecuteAsync("DELETE FROM Designations WHERE Id = @id", new { id }) > 0;
        }

        public async Task<Designation?> GetByIdAsync(int id)
        {
            return await _db.QueryFirstOrDefaultAsync<Designation>("SELECT * FROM Designations WHERE Id = @id", new { id });
        }

        public async Task<List<Designation>> GetAllAsync()
        {
            return (await _db.QueryAsync<Designation>("SELECT * FROM Designations")).ToList();
        }

        public async Task<int[]> BulkInsertAsync(List<Designation> designations)
        {
            var existing = (await GetAllAsync());

            var toInsert = designations
                .Where(d => !existing.Any(e =>
                    string.Equals(e.Title.Trim(), d.Title.Trim(), StringComparison.OrdinalIgnoreCase)))
                .ToList();

            var ids = new List<int>();
            foreach (var d in toInsert)
            {
                var id = await CreateAsync(d);
                ids.Add(id);
            }

            return ids.ToArray();
        }
        public async Task<Designation?> GetByTitleAsync(string title)
        {
            string query = "SELECT * FROM Designations WHERE Title = @Title";
            return await _db.QueryFirstOrDefaultAsync<Designation>(query, new { Title = title });
        }
    }
}
