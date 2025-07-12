using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.BLL.Interfaces;
using HIT.Common.DTOs.WorkLocation;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;

namespace HIT.BLL.Services
{
    public class WorkLocationService : IWorkLocationService
    {
        private readonly IWorkLocationRepository _repo;

        public WorkLocationService(IWorkLocationRepository repo)
        {
            _repo = repo;
        }

        public async Task<WorkLocationResponse?> CreateAsync(WorkLocationRequest request, int userId)
        {
            var location = new WorkLocation
            {
                Name = request.Name,
                AddressLine1 = request.AddressLine1,
                AddressLine2 = request.AddressLine2,
                State = request.State,
                City = request.City,
                PinCode = request.PinCode,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId.ToString()
            };

            var existing = await _repo.GetDuplicateAsync(location);
            if (existing != null)
            {
                return null; // Duplicate found, handle in controller
            }

            var id = await _repo.CreateAsync(location);
            var created = await _repo.GetByIdAsync(id);

            return created == null ? null : new WorkLocationResponse
            {
                Id = created.Id,
                Name = created.Name,
                AddressLine1 = created.AddressLine1,
                AddressLine2 = created.AddressLine2,
                State = created.State,
                City = created.City,
                PinCode = created.PinCode
            };
        }

        public async Task<bool> UpdateAsync(int id, WorkLocationRequest request, int userId)
        {
            var location = new WorkLocation
            {
                Name = request.Name,
                AddressLine1 = request.AddressLine1,
                AddressLine2 = request.AddressLine2,
                State = request.State,
                City = request.City,
                PinCode = request.PinCode,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = userId.ToString()
            };

            return await _repo.UpdateAsync(id, location);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }

        public async Task<WorkLocationResponse?> GetByIdAsync(int id)
        {
            var l = await _repo.GetByIdAsync(id);
            if (l == null) return null;

            return new WorkLocationResponse
            {
                Id = l.Id,
                Name = l.Name,
                AddressLine1 = l.AddressLine1,
                AddressLine2 = l.AddressLine2,
                State = l.State,
                City = l.City,
                PinCode = l.PinCode
            };
        }

        public async Task<List<WorkLocationResponse>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(l => new WorkLocationResponse
            {
                Id = l.Id,
                Name = l.Name,
                AddressLine1 = l.AddressLine1,
                AddressLine2 = l.AddressLine2,
                State = l.State,
                City = l.City,
                PinCode = l.PinCode
            }).ToList();
        }
    }
}
