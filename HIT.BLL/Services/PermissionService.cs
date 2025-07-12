using HIT.Common.DTOs.Permission;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.BLL.Interfaces;
namespace HIT.BLL.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly IPermissionRepository _repo;

        public PermissionService(IPermissionRepository repo)
        {
            _repo = repo;
        }

        public async Task<int> CreateOrUpdateAsync(PermissionRequest request)
        {
            var existing = await _repo.GetByAdminIdAndModuleAsync(request.AdminUserId, request.ModuleName);

            var model = new Permission
            {
                AdminUserId = request.AdminUserId,
                ModuleName = request.ModuleName,
                CanView = request.CanView,
                CanCreate = request.CanCreate,
                CanEdit = request.CanEdit,
                CanDelete = request.CanDelete
            };

            return existing == null
                ? await _repo.CreateAsync(model)
                : await _repo.UpdateAsync(model) ? existing.Id : -1;
        }

        public async Task<List<PermissionResponse>> GetByAdminAsync(int adminUserId)
        {
            var list = await _repo.GetByAdminIdAsync(adminUserId);
            return list.Select(p => new PermissionResponse
            {
                Id = p.Id,
                AdminUserId = p.AdminUserId,
                ModuleName = p.ModuleName,
                CanView = p.CanView,
                CanCreate = p.CanCreate,
                CanEdit = p.CanEdit,
                CanDelete = p.CanDelete
            }).ToList();
        }
    }
}
