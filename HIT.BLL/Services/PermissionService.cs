using HIT.BLL.Interfaces;
using HIT.Common.DTOs.Permission;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.ModuleMaster;
using HIT.DAL.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
namespace HIT.BLL.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly IPermissionRepository _repo;
        private readonly IModuleRepository _moduleRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;


        public PermissionService(IPermissionRepository repo , IModuleRepository moduleRepository , ITokenHelper tokenHelper , IHttpContextAccessor httpContextAccessor)
        {
            _repo = repo;
            _moduleRepository = moduleRepository;
            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;

        }

        public async Task<PermissionResponse> CreateOrUpdateAsync(PermissionRequest request)
        {
            int companyId = GetCurrentCompanyId();

            if (request.ModuleId <= 0)
                throw new ArgumentException("ModuleId is required.");

            var userName = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c =>
                    c.Type == ClaimTypes.Name ||
                    c.Type == "name" ||
                    c.Type.EndsWith("/name"))?.Value;

            if (string.IsNullOrWhiteSpace(userName))
                throw new ArgumentException("CreatedBy is required.");

            // Check if permission exists using ModuleId
            var existing = await _repo.GetByAdminIdAndModuleAsync(request.AdminUserId, request.ModuleId);

            var model = new Permission
            {
                AdminUserId = request.AdminUserId,
                ModuleId = request.ModuleId,   // Use ModuleId, not ModuleName
                CanView = request.CanView,
                CanCreate = request.CanCreate,
                CanEdit = request.CanEdit,
                CanDelete = request.CanDelete,
                CreatedBy = userName,
                CompanyId = companyId,
                CreatedAt = DateTime.UtcNow,
            };

            if (existing == null)
                model.Id = await _repo.CreateAsync(model);
            else
            {
                var updated = await _repo.UpdateAsync(model);
                if (!updated) throw new Exception("Update failed.");
                model.Id = existing.Id;
            }

            // Optionally fetch ModuleName from Modules table if needed
            var module = await _moduleRepository.GetByIdAsync(request.ModuleId);

            return new PermissionResponse
            {
                Id = model.Id,
                AdminUserId = model.AdminUserId,
                ModuleId = model.ModuleId,
                ModuleName = module?.ModuleName,
                CanView = model.CanView,
                CanCreate = model.CanCreate,
                CanEdit = model.CanEdit,
                CanDelete = model.CanDelete,
                CreatedBy = model.CreatedBy,
                CompanyId = model.CompanyId,
                CreatedAt = model.CreatedAt
            };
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








        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);

            // Debug logging for claims
            var claims = _httpContextAccessor.HttpContext?.User?.Claims;
            if (claims != null)
            {
                Console.WriteLine("[DEBUG] Claims in HttpContext:");
                foreach (var c in claims)
                    Console.WriteLine($"{c.Type} = {c.Value}");
            }

            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

            return companyId.Value;
        }

    }
}
