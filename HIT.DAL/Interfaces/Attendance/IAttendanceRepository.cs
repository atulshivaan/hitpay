using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.DAL.Models.Attendance;

namespace HIT.DAL.Interfaces.Attendance
{
    public interface IAttendanceRepository
    {
        Task<int> CreateAttendanceAsync(EmployeeAttendance attendance);
        Task<List<EmployeeAttendance>> GetAllAttendancesAsync(int companyId);
        Task<EmployeeAttendance?> GetAttendanceByIdAsync(int attendanceId, int companyId);
        Task<bool> UpdateAttendanceAsync(EmployeeAttendance attendance);
        Task<bool> DeleteAttendanceAsync(int attendanceId, int companyId);
    }
}

