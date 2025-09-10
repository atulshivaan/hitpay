using System;
using HIT.Common.DTOs.Attendance;
using HIT.DAL.Models.Attendance;

namespace HIT.BLL.Mappers
{
    public static class AttendanceMapper
    {
        public static EmployeeAttendance ToEmployeeAttendance(this CreateAttendanceRequest dto)
        {
            return new EmployeeAttendance
            {
                EmployeeId = dto.EmployeeId,
                AttendanceDate = dto.AttendanceDate,
                InTime = dto.InTime,
                OutTime = dto.OutTime,
                Status = dto.Status,
                WorkType = dto.WorkType,
                ShiftId = dto.ShiftId
            };
        }

        public static EmployeeAttendance ToEmployeeAttendance(this UpdateAttendanceRequest dto)
        {
            return new EmployeeAttendance
            {
                AttendanceId = dto.AttendanceId, // now INT, no conversion needed
                EmployeeId = dto.EmployeeId,
                AttendanceDate = dto.AttendanceDate,
                InTime = dto.InTime,
                OutTime = dto.OutTime,
                Status = dto.Status,
                WorkType = dto.WorkType,
                ShiftId = dto.ShiftId
            };
        }

        public static AttendanceResponse ToAttendanceResponse(this EmployeeAttendance model)
        {
            return new AttendanceResponse
            {
                AttendanceId = model.AttendanceId, // INT now
                EmployeeId = model.EmployeeId,
                AttendanceDate = model.AttendanceDate,
                InTime = model.InTime,
                OutTime = model.OutTime,
                TotalHours = model.TotalHours,
                Status = model.Status,
                WorkType = model.WorkType,
                ShiftId = model.ShiftId,
                Latitude= model.Latitude,
                Longitude= model.Longitude,
                CreatedAt = model.CreatedAt,
               
            };
        }
    }
}
