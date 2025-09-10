using HIT.BLL.Interfaces.Attendance;
using HIT.Common.DTOs.Attendance;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;

        public AttendanceController(IAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateAttendanceRequest request)
        {
            try
            {
                var latClaim = User.FindFirst("Latitude")?.Value;
                var longClaim = User.FindFirst("Longitude")?.Value;

                double? latitude = double.TryParse(latClaim, out var la) ? la : null;
                double? longitude = double.TryParse(longClaim, out var lo) ? lo : null;

                var attendance = await _attendanceService.CreateAttendanceAsync(request, latitude, longitude);

                return Ok(attendance);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateAttendanceRequest request)
        {
            try
            {
                var latClaim = User.FindFirst("Latitude")?.Value;
                var longClaim = User.FindFirst("Longitude")?.Value;

                double? latitude = double.TryParse(latClaim, out var la) ? la : null;
                double? longitude = double.TryParse(longClaim, out var lo) ? lo : null;

                var result = await _attendanceService.UpdateAttendanceAsync(request, latitude, longitude);

                if (!result)
                    return NotFound(new { Message = "Attendance not found" });

                return Ok(new
                {
                    Message = "Attendance updated successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _attendanceService.DeleteAttendanceAsync(id);

                return result
                    ? Ok(new { Message = "Attendance deleted successfully" })
                    : Ok(new { Message = "Attendance already deleted or does not exist" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var attendance = await _attendanceService.GetAttendanceByIdAsync(id);
                if (attendance == null)
                    return NotFound(new { Message = "Attendance not found" });

                return Ok(attendance);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var attendances = await _attendanceService.GetAllAttendancesAsync();
                return Ok(attendances);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}
