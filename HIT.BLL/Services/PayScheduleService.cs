using HIT.BLL.Interfaces;
using HIT.Common.DTOs.PaySchedule;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.BLL.Services
{
    public class PayScheduleService : IPayScheduleService
    {
        private readonly IPayScheduleRepository _repo;
        private readonly IImportExportService<PaySchedule> _importExport;

        public PayScheduleService(IPayScheduleRepository repo, IImportExportService<PaySchedule> importExport)
        {
            _repo = repo;
            _importExport = importExport;
        }

        public async Task<int> CreateAsync(PayScheduleRequest request)
        {
            var model = MapToModel(request);
            return await _repo.CreateAsync(model);
        }

        public async Task<List<int>> CreateBulkAsync(PayScheduleBulkRequest request)
        {
            var ids = new List<int>();

            foreach (var schedule in request.PaySchedules)
            {
                var paySchedule = MapToModel(schedule);
                var id = await _repo.CreateAsync(paySchedule);
                ids.Add(id);
            }

            return ids;
        }

        public async Task<PayScheduleResponse?> GetByIdAsync(int id)
        {
            var model = await _repo.GetByIdAsync(id);
            return model == null ? null : MapToResponse(model);
        }

        public async Task<List<PayScheduleResponse>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(MapToResponse).ToList();
        }

        public async Task<bool> UpdateAsync(PayScheduleRequest request, int id)
        {
            var model = MapToModel(request);
            model.Id = id;
            return await _repo.UpdateAsync(model);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }

        public async Task<int> ImportFromExcelAsync(IFormFile file)
        {
            using var stream = file.OpenReadStream();
            var data = await _importExport.ImportAsync(stream);
            int count = 0;

            foreach (var item in data)
            {
                await _repo.CreateAsync(item);
                count++;
            }

            return count;
        }

        public async Task<byte[]> ExportToExcelAsync()
        {
            return await _importExport.ExportAsync();
        }

        // 🔁 Shared Mapping Helpers
        private PaySchedule MapToModel(PayScheduleRequest request)
        {
            return new PaySchedule
            {
                Name = request.Name,
                WorkWeekDays = request.WorkWeekDays,
                SalaryBasedOn = request.SalaryBasedOn,
                OrganizationWorkingDays = request.OrganizationWorkingDays,
                PayOnType = request.PayOnType,
                SpecificPayDay = request.SpecificPayDay,
                FirstPayrollStartFrom = request.FirstPayrollStartFrom,
                PayFrequency = request.PayFrequency
            };
        }

        private PayScheduleResponse MapToResponse(PaySchedule model)
        {
            return new PayScheduleResponse
            {
                Id = model.Id,
                Name = model.Name,
                WorkWeekDays = model.WorkWeekDays,
                SalaryBasedOn = model.SalaryBasedOn,
                OrganizationWorkingDays = model.OrganizationWorkingDays,
                PayOnType = model.PayOnType,
                SpecificPayDay = model.SpecificPayDay,
                FirstPayrollStartFrom = model.FirstPayrollStartFrom,
                PayFrequency = model.PayFrequency
            };
        }
    }
}
