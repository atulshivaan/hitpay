using HIT.Common.DTOs.Attendance;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Attendance
{
    public interface IAttendanceService
    {
        Task<AttendanceResponse> CreateAttendanceAsync(CreateAttendanceRequest request, double? latitude, double? longitude);
        Task<bool> UpdateAttendanceAsync(UpdateAttendanceRequest request, double? latitude, double? longitude);
        Task<bool> DeleteAttendanceAsync(int attendanceId);
        Task<AttendanceResponse?> GetAttendanceByIdAsync(int attendanceId);
        Task<IEnumerable<AttendanceResponse>> GetAllAttendancesAsync();
    }
}
