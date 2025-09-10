using HIT.BLL.Interfaces.Salary;
using HIT.Common.DTOs.Salary;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalaryController : ControllerBase
    {
        private readonly ISalaryService _salaryService;

        public SalaryController(ISalaryService salaryService)
        {
            _salaryService = salaryService;
        }

        // 🔨 CREATE Salary
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] SalaryDetailsRequestDto request)
        {
            try
            {
                var result = await _salaryService.CreateSalaryAsync(request);

                return Ok(new
                {
                    message = "Salary created successfully",
                    data = result,
                    ignoredComponents = result.IgnoredComponents ?? new List<string>()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error creating salary", error = ex.Message });
            }
        }

        // ✏️ UPDATE Salary
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] SalaryDetailsRequestDto request)
        {
            try
            {
                var result = await _salaryService.UpdateSalaryAsync(request);

                return Ok(new
                {
                    message = "Salary updated successfully",
                    data = result,
                    ignoredComponents = result.IgnoredComponents ?? new List<string>()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating salary", error = ex.Message });
            }
        }

        // 🔎 GET by SalaryId
        [HttpGet("{salaryId}")]
        public async Task<IActionResult> GetById(int salaryId)
        {
            try
            {
                var result = await _salaryService.GetSalaryByIdAsync(salaryId);
                if (result == null)
                    return NotFound(new { message = "Salary record not found" });

                return Ok(new { data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving salary", error = ex.Message });
            }
        }

        // 📅 GET by Employee + Month + Year
        [HttpGet("by-employee")]
        public async Task<IActionResult> GetByEmployee([FromQuery] int employeeId, [FromQuery] int year, [FromQuery] int month)
        {
            try
            {
                var result = await _salaryService.GetSalaryByEmployeeAsync(employeeId, year, month);
                return Ok(new { data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving employee salary", error = ex.Message });
            }
        }

        // 📆 GET Salary Periods
        [HttpGet("periods")]
        public async Task<IActionResult> GetSalaryPeriods([FromQuery] int employeeId)
        {
            try
            {
                var result = await _salaryService.GetSalaryPeriodsAsync(employeeId);
                return Ok(new { data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving salary periods", error = ex.Message });
            }
        }
        [HttpGet("ExportSalary")]
        public async Task<IActionResult> ExportSalary(int employeeId, int year, int month)
        {
            var fileBytes = await _salaryService.ExportSalaryAsync(employeeId, year, month);
            return File(fileBytes,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "SalaryDetails.xlsx");
        }
        [HttpPost("ImportSalary")]
        public async Task<IActionResult> ImportSalary(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            using var stream = file.OpenReadStream();
            await _salaryService.ImportSalaryAsync(stream);

            return Ok(new { message = "Salary data imported successfully" });
        }
        [HttpGet("ExportAllSalaries")]
        public async Task<IActionResult> ExportAllSalaries()
        {
            var fileBytes = await _salaryService.ExportAllSalariesAsync();
            return File(fileBytes,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "AllSalaries.xlsx");
        }
    }
}
