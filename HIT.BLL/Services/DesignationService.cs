using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.BLL.Interfaces;
using HIT.Common.DTOs.Designation;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;

namespace HIT.BLL.Services
{
    public class DesignationService : IDesignationService
    {
        private readonly IDesignationRepository _repo;

        public DesignationService(IDesignationRepository repo)
        {
            _repo = repo;
        }

        public async Task<int> CreateAsync(DesignationRequest request)
        {
            var designation = new Designation
            {
                Title = request.Title,
                Level = request.Level
            };
            return await _repo.CreateAsync(designation);
        }

        public async Task<bool> UpdateAsync(int id, DesignationRequest request)
        {
            var designation = new Designation
            {
                Title = request.Title,
                Level = request.Level
            };
            return await _repo.UpdateAsync(id, designation);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }

        public async Task<DesignationResponse?> GetByIdAsync(int id)
        {
            var d = await _repo.GetByIdAsync(id);
            return d == null ? null : new DesignationResponse
            {
                Id = d.Id,
                Title = d.Title,
                Level = d.Level
            };
        }

        public async Task<List<DesignationResponse>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(d => new DesignationResponse
            {
                Id = d.Id,
                Title = d.Title,
                Level = d.Level
            }).ToList();
        }

        public async Task<int[]> BulkInsertAsync(List<DesignationRequest> requests)
        {
            var data = requests.Select(r => new Designation
            {
                Title = r.Title,
                Level = r.Level
            }).ToList();

            return await _repo.BulkInsertAsync(data);
        }

        public async Task<DesignationImportResult> ImportWithSummaryAsync(List<DesignationRequest> requests)
        {
            var existing = await _repo.GetAllAsync();

            var toInsert = new List<Designation>();
            var skipped = new List<string>();

            foreach (var req in requests)
            {
                bool isDuplicate = existing.Any(e =>
                    e.Title.Trim().Equals(req.Title.Trim(), StringComparison.OrdinalIgnoreCase));

                if (isDuplicate)
                {
                    skipped.Add(req.Title);
                    continue;
                }

                toInsert.Add(new Designation
                {
                    Title = req.Title,
                    Level = req.Level
                });
            }

            var insertedIds = await _repo.BulkInsertAsync(toInsert);

            return new DesignationImportResult
            {
                InsertedIds = insertedIds,
                SkippedDuplicates = skipped
            };
        }
    }
}
