using HIT.BLL.Interfaces;
using HIT.Common.DTOs.Employee;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/employee-auth")]
    public class EmployeeAuthController : ControllerBase
    {
        private readonly IEmployeeAuthService _authService; // ✅ Fixed here

        public EmployeeAuthController(IEmployeeAuthService authService) // ✅ Constructor matches
        {
            _authService = authService;
        }

        // 🔐 Setup Employee Password via Token
        [HttpPost("setup-password")]
        public async Task<IActionResult> SetupPassword([FromBody] SetupPasswordRequest request)
        {
            try
            {
                Console.WriteLine("🔧 [POST] /employee-auth/setup-password HIT");
                var response = await _authService.SetupEmployeePasswordAsync(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Setup Error: {ex.Message}");
                return StatusCode(500, new { message = ex.Message });
            }
        }
        [HttpPost("login")]
        public async Task<IActionResult> EmployeeLogin([FromBody] EmployeeLoginRequest request)
        {
            try
            {
                Console.WriteLine("🔑 [POST] /employee-auth/login HIT");
                var response = await _authService.EmployeeLoginAsync(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Login Error: {ex.Message}");
                return StatusCode(401, new { message = ex.Message });
            }
        }


    }
}
