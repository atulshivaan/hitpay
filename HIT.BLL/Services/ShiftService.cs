using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HIT.BLL.Interfaces;
using HIT.Common.DTOs.Shift;
using HIT.Common.Helpers;
using HIT.DAL.Interfaces;
using HIT.DAL.Models.ShiftModles;

namespace HIT.BLL.Services
{
    public class ShiftService : IShiftService
    {
        public readonly IShiftRepository _repo;
        public readonly IDepartmentRepository _deptRepo;

        public ShiftService(IShiftRepository repo, IDepartmentRepository deptRepo)
        {
            _repo = repo;
            _deptRepo = deptRepo;
        }

        public async Task<int> CreateShiftAsync(ShiftRequest request)
        {
            var shift = MapToEntity(request);
            return await _repo.CreateShiftAsync(shift, request.DepartmentIds);
        }

        public async Task<bool> UpdateShiftAsync(int id, ShiftRequest request)
        {
            var shift = MapToEntity(request);
            return await _repo.UpdateShiftAsync(id, shift, request.DepartmentIds);
        }

        public async Task<bool> DeleteShiftAsync(int id)
        {
            return await _repo.DeleteShiftAsync(id);
        }

        public async Task<ShiftResponse?> GetShiftByIdAsync(int id)
        {
            var shift = await _repo.GetShiftByIdAsync(id);
            if (shift == null) return null;

            return MapToResponse(shift);
        }

        public async Task<List<ShiftResponse>> GetAllShiftAsync()
        {
            var shifts = await _repo.GetAllShiftAsync();
            return shifts.Select(MapToResponse).ToList();
        }

        public async Task<byte[]> ExportShiftAsync()
        {
            var shifts = await _repo.GetAllShiftAsync();
            var exportList = new List<ShiftImportExportDTO>();

            foreach (var shift in shifts)
            {
                var dto = new ShiftImportExportDTO
                {
                    ShiftName = shift.ShiftName,
                    ShiftStart = shift.ShiftStart,
                    ShiftEnd = shift.ShiftEnd,
                    IsShiftMarginEnabled = shift.IsShiftMarginEnabled,
                    MarginBeforeShift = shift.MarginBeforeShift ?? TimeSpan.Zero,
                    MarginAfterShift = shift.MarginAfterShift ?? TimeSpan.Zero,
                    IsCoreHoursEnabled = shift.IsCoreHoursEnabled,
                    CoreStart = shift.CoreStart,
                    CoreEnd = shift.CoreEnd,
                    IsWeekendBasedOnLocation = shift.IsWeekendBasedOnLocation,
                    HasShiftAllowance = shift.HasShiftAllowance,
                    ShiftAllowanceAmount = shift.ShiftAllowanceAmount,
                    Departments = shift.DepartmentShifts.Select(ds => ds.DepartmentId.ToString()).ToList()
                };

                exportList.Add(dto);
            }

            return ExcelHelper.ExportToExcel(exportList, "Shifts");
        }

        public async Task<int[]> ImportShiftAsync(List<ShiftRequest> shifts)
        {
            var shiftEntities = shifts.Select(s => MapToEntity(s)).ToList();
            return await _repo.BulkInsertShiftAsync(shiftEntities);
        }

        // ==================
        // ✨ Helper methods ✨
        // ==================

        private Shift MapToEntity(ShiftRequest r) => new()
        {
            ShiftName = r.ShiftName,
            ShiftStart = r.ShiftStart,
            ShiftEnd = r.ShiftEnd,
            IsShiftMarginEnabled = r.IsShiftMarginEnabled,
            MarginBeforeShift = r.MarginBeforeShift ?? TimeSpan.Zero,
            MarginAfterShift = r.MarginAfterShift ?? TimeSpan.Zero,
            IsCoreHoursEnabled = r.IsCoreHoursEnabled,
            CoreStart = r.CoreStart,
            CoreEnd = r.CoreEnd,
            IsWeekendBasedOnLocation = r.IsWeekendBasedOnLocation,
            HasShiftAllowance = r.HasShiftAllowance,
            ShiftAllowanceAmount = r.ShiftAllowanceAmount
        };

        private ShiftResponse MapToResponse(Shift s) => new()
        {
            Id = s.Id,
            ShiftName = s.ShiftName,
            ShiftStart = s.ShiftStart,
            ShiftEnd = s.ShiftEnd,
            IsShiftMarginEnabled = s.IsShiftMarginEnabled,
            MarginBeforeShift = s.MarginBeforeShift,
            MarginAfterShift = s.MarginAfterShift,
            IsCoreHoursEnabled = s.IsCoreHoursEnabled,
            CoreStart = s.CoreStart,
            CoreEnd = s.CoreEnd,
            IsWeekendBasedOnLocation = s.IsWeekendBasedOnLocation,
            HasShiftAllowance = s.HasShiftAllowance,
            ShiftAllowanceAmount = s.ShiftAllowanceAmount,
            DepartmentIds = s.DepartmentShifts.Select(d => d.DepartmentId).ToList()
        };
    }
}
