using HIT.BLL.Interfaces.EmployeeLeave;
using HIT.Common.DTOs.EmployeeLeave;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HIT.API.Controllers.EmployeeLeave
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeLeaveController : ControllerBase
    {
        private readonly IEmployeeLeaveService _employeeLeaveService;

        public EmployeeLeaveController(IEmployeeLeaveService employeeLeaveService)
        {
            _employeeLeaveService = employeeLeaveService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployeeApplyLeave([FromBody] EmployeeLeaveRequest request)
        {
            if (request == null)
            {
                Console.WriteLine("[DEBUG] CreateEmployeeApplyLeave: Request body is null.");
                return BadRequest(new { message = "Leave data is required." });
            }

            try
            {
                // Debug: log incoming request
                Console.WriteLine("[DEBUG] CreateEmployeeApplyLeave Request:");
                Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(request));

                // Extract SubmittedBy from claims safely
                string submittedBy = User.Identity?.IsAuthenticated == true
                    ? User.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? User.Identity?.Name
                      ?? User.FindFirstValue(ClaimTypes.Email)
                      ?? "System"
                    : "TestUser";

                Console.WriteLine($"[DEBUG] SubmittedBy resolved as: {submittedBy}");

                var response = await _employeeLeaveService.CreateEmployeeApplyLeave(request);

                Console.WriteLine("[DEBUG] Employee Leave Created Successfully:");
                Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(response));

                return Ok(new
                {
                    status = 201,
                    message = "Employee Leave Applied Successfully",
                    data = response
                });
            }
            catch (Exception ex)
            {
                // Log full exception details
                Console.WriteLine("[ERROR] CreateEmployeeApplyLeave failed:");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                return StatusCode(500, new
                {
                    message = "Something went wrong. Please try again later.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployeeAppliedLeave()
        {
            try
            {
                var employeeAppliedLeave = await _employeeLeaveService.GetAllEmployeeLeaves();

                // Debug: log the number of records fetched
                Console.WriteLine($"[DEBUG] Fetched {employeeAppliedLeave?.Count ?? 0} employee leave records.");

                return Ok(new
                {
                    statusCode = 200,
                    message = "Employee Leaves Fetched Successfully",
                    data = employeeAppliedLeave
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetAllEmployeeAppliedLeave failed:");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                return StatusCode(500, new
                {
                    message = "Error retrieving Employee leaves",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
    }
}
