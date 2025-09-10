using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
namespace HIT.DAL.Repositories
{
    public class PermissionRepository : IPermissionRepository
    {
        private readonly IDbConnection _db;

        public PermissionRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<int> CreateAsync(Permission permission)
        {
            var sql = @"INSERT INTO Permissions (AdminUserId, ModuleId, CanView, CanCreate, CanEdit, CanDelete, CompanyId)
                VALUES (@AdminUserId, @ModuleId, @CanView, @CanCreate, @CanEdit, @CanDelete, @CompanyId);
                SELECT CAST(SCOPE_IDENTITY() as int)";
            return await _db.ExecuteScalarAsync<int>(sql, permission);
        }

        public async Task<bool> UpdateAsync(Permission permission)
        {
            var sql = @"UPDATE Permissions SET CanView=@CanView, CanCreate=@CanCreate,
                CanEdit=@CanEdit, CanDelete=@CanDelete
                WHERE AdminUserId=@AdminUserId AND ModuleId=@ModuleId";
            return (await _db.ExecuteAsync(sql, permission)) > 0;
        }

        public async Task<Permission?> GetByAdminIdAndModuleAsync(int adminUserId, int moduleId)
        {
            return await _db.QueryFirstOrDefaultAsync<Permission>(
                "SELECT * FROM Permissions WHERE AdminUserId = @adminUserId AND ModuleId = @moduleId",
                new { adminUserId, moduleId });
        }

        public async Task<List<Permission>> GetByAdminIdAsync(int adminUserId)
        {
            return (await _db.QueryAsync<Permission>("SELECT * FROM Permissions WHERE AdminUserId = @adminUserId", new { adminUserId })).ToList();
        }

      
    }
}
