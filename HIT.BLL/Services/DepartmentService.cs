using HIT.BLL.Interfaces;
using HIT.Common.DTOs.Department;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using HIT.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _repo;

        public DepartmentService(IDepartmentRepository repo)
        {
            _repo = repo;
        }

        public async Task<int> CreateAsync(DepartmentRequest request)
        {
            var dept = new Department
            {
                Name = request.Name,
                Description = request.Description,
                AdminUserId = request.AdminUserId
            };
            return await _repo.CreateAsync(dept);
        }

        public async Task<bool> UpdateAsync(int id, DepartmentRequest request)
        {
            var dept = new Department
            {
                Name = request.Name,
                Description = request.Description
            };
            return await _repo.UpdateAsync(id, dept);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }

        public async Task<DepartmentResponse?> GetByIdAsync(int id)
        {
            var dept = await _repo.GetByIdAsync(id);
            return dept == null ? null : new DepartmentResponse
            {
                Id = dept.Id,
                Name = dept.Name,
                Description = dept.Description,
                AdminUserId = dept.AdminUserId
            };
        }

        public async Task<List<DepartmentResponse>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(d => new DepartmentResponse
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                AdminUserId = d.AdminUserId
            }).ToList();
        }

        public async Task<int[]> CreateBulkAsync(List<DepartmentRequest> requests)
        {
            var departments = requests.Select(r => new Department
            {
                Name = r.Name,
                Description = r.Description,
                AdminUserId = r.AdminUserId
            }).ToList();

            return await _repo.BulkInsertAsync(departments);
        }
        public async Task BulkInsertAsync(List<DepartmentRequest> departmentRequests)
        {
            var departments = departmentRequests.Select(d => new Department
            {
                Name = d.Name,
                Description = d.Description,
                AdminUserId = d.AdminUserId
            }).ToList();

            await _repo.BulkInsertAsync(departments);
        }
       
    }
}
