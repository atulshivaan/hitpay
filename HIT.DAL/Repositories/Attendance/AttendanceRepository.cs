using Dapper;
using HIT.DAL.Interfaces.Attendance;
using HIT.DAL.Models.Attendance;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Attendance
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly string _connectionString;

        public AttendanceRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<int> CreateAttendanceAsync(EmployeeAttendance attendance)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var query = @"
                INSERT INTO EmployeeAttendance 
                (EmployeeId, AttendanceDate, InTime, OutTime, TotalHours, Status, WorkType, ShiftId, CreatedAt, Latitude, Longitude, CompanyId)
                VALUES
                (@EmployeeId, @AttendanceDate, @InTime, @OutTime, @TotalHours, @Status, @WorkType, @ShiftId, @CreatedAt, @Latitude, @Longitude, @CompanyId);
                SELECT CAST(SCOPE_IDENTITY() as int);";

                var attendanceId = await conn.QuerySingleAsync<int>(query, attendance);
                return attendanceId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CreateAttendanceAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<List<EmployeeAttendance>> GetAllAttendancesAsync(int companyId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var query = "SELECT * FROM EmployeeAttendance WHERE CompanyId = @CompanyId ORDER BY AttendanceDate DESC";
                var result = await conn.QueryAsync<EmployeeAttendance>(query, new { CompanyId = companyId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAllAttendancesAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<EmployeeAttendance?> GetAttendanceByIdAsync(int attendanceId, int companyId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var query = "SELECT * FROM EmployeeAttendance WHERE AttendanceId = @AttendanceId AND CompanyId = @CompanyId";
                return await conn.QueryFirstOrDefaultAsync<EmployeeAttendance>(query, new { AttendanceId = attendanceId, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAttendanceByIdAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateAttendanceAsync(EmployeeAttendance attendance)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var query = @"
                UPDATE EmployeeAttendance
                SET EmployeeId = @EmployeeId,
                    AttendanceDate = @AttendanceDate,
                    InTime = @InTime,
                    OutTime = @OutTime,
                    TotalHours = @TotalHours,
                    Status = @Status,
                    WorkType = @WorkType,
                    ShiftId = @ShiftId,
                    UpdatedAt = @UpdatedAt,
                    Latitude = @Latitude,
                    Longitude = @Longitude
                WHERE AttendanceId = @AttendanceId AND CompanyId = @CompanyId";

                var rowsAffected = await conn.ExecuteAsync(query, new
                {
                    attendance.AttendanceId,
                    attendance.EmployeeId,
                    attendance.AttendanceDate,
                    attendance.InTime,
                    attendance.OutTime,
                    attendance.TotalHours,
                    attendance.Status,
                    attendance.WorkType,
                    attendance.ShiftId,
                    UpdatedAt = DateTime.UtcNow,
                    attendance.Latitude,
                    attendance.Longitude,
                    attendance.CompanyId
                });

                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UpdateAttendanceAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteAttendanceAsync(int attendanceId, int companyId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var query = "DELETE FROM EmployeeAttendance WHERE AttendanceId = @AttendanceId AND CompanyId = @CompanyId";
                var rowsAffected = await conn.ExecuteAsync(query, new { AttendanceId = attendanceId, CompanyId = companyId });
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DeleteAttendanceAsync] ERROR: {ex.Message}");
                throw;
            }
        }
    }
}
