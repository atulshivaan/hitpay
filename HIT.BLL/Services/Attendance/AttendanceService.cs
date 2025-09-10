using HIT.BLL.Interfaces.Attendance;
using HIT.BLL.Mappers;
using HIT.Common.DTOs.Attendance;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Attendance;
using HIT.DAL.Models.Attendance;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Attendance
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public AttendanceService(
            IAttendanceRepository attendanceRepository,
            ITokenHelper tokenHelper,
            IHttpContextAccessor httpContextAccessor)
        {
            _attendanceRepository = attendanceRepository;
            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<AttendanceResponse> CreateAttendanceAsync(CreateAttendanceRequest request, double? latitude, double? longitude)
        {
            int companyId = GetCurrentCompanyId();

            if (request.InTime.HasValue && request.OutTime.HasValue && request.InTime > request.OutTime)
                throw new ArgumentException("InTime cannot be after OutTime.");

            var model = request.ToEmployeeAttendance();

            // Combine AttendanceDate + Time
            if (request.InTime.HasValue)
                model.InTime = request.AttendanceDate.Date + request.InTime.Value.TimeOfDay;

            if (request.OutTime.HasValue)
                model.OutTime = request.AttendanceDate.Date + request.OutTime.Value.TimeOfDay;

            // Calculate total hours
            if (model.InTime.HasValue && model.OutTime.HasValue)
                model.TotalHours = (model.OutTime.Value - model.InTime.Value).TotalHours;

            model.Latitude = latitude;
            model.Longitude = longitude;
            model.CompanyId = companyId;

            var attendanceId = await _attendanceRepository.CreateAttendanceAsync(model);

            var saved = await _attendanceRepository.GetAttendanceByIdAsync(attendanceId, companyId);
            return saved?.ToAttendanceResponse() ?? throw new Exception("Failed to retrieve created attendance.");
        }

        public async Task<bool> UpdateAttendanceAsync(UpdateAttendanceRequest request, double? latitude, double? longitude)
        {
            int companyId = GetCurrentCompanyId();

            if (request.AttendanceId <= 0)
                throw new ArgumentException("Invalid attendance ID.");

            if (request.InTime.HasValue && request.OutTime.HasValue && request.InTime > request.OutTime)
                throw new ArgumentException("InTime cannot be after OutTime.");

            var model = request.ToEmployeeAttendance();

            if (request.InTime.HasValue)
                model.InTime = request.AttendanceDate.Date + request.InTime.Value.TimeOfDay;

            if (request.OutTime.HasValue)
                model.OutTime = request.AttendanceDate.Date + request.OutTime.Value.TimeOfDay;

            if (model.InTime.HasValue && model.OutTime.HasValue)
                model.TotalHours = (model.OutTime.Value - model.InTime.Value).TotalHours;

            model.Latitude = latitude;
            model.Longitude = longitude;
            model.CompanyId = companyId;

            return await _attendanceRepository.UpdateAttendanceAsync(model);
        }

        public async Task<bool> DeleteAttendanceAsync(int attendanceId)
        {
            int companyId = GetCurrentCompanyId();
            return await _attendanceRepository.DeleteAttendanceAsync(attendanceId, companyId);
        }

        public async Task<AttendanceResponse?> GetAttendanceByIdAsync(int attendanceId)
        {
            int companyId = GetCurrentCompanyId();
            var model = await _attendanceRepository.GetAttendanceByIdAsync(attendanceId, companyId);
            return model?.ToAttendanceResponse();
        }

        public async Task<IEnumerable<AttendanceResponse>> GetAllAttendancesAsync()
        {
            int companyId = GetCurrentCompanyId();
            var models = await _attendanceRepository.GetAllAttendancesAsync(companyId);
            return models.Select(x => x.ToAttendanceResponse());
        }

        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);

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
