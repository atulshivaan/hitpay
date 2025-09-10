using HIT.BLL.Interfaces;
using HIT.Common.DTOs.Employee;
using HIT.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Security.Claims;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly IPermissionService _permissionService;

        public EmployeeController(IEmployeeService employeeService, IPermissionService permissionService)
        {
            _employeeService = employeeService;
            _permissionService = permissionService;
        }

        // 🔒 CREATE
        [HttpPost]
        // [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<IActionResult> Create([FromBody] EmployeeRequest request)
        {
            int currentUserId = GetCurrentUserId();
            string module = "Employee";

            if (!await HasPermission(currentUserId, module, PermissionType.Create))
            {
                return new ObjectResult("You don't have permission to create employee records.")
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }

            var id = await _employeeService.CreateAsync(request);
            return Ok(new { id });
        }

        // 🔄 UPDATE
        [HttpPut("{id}")]
        // [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] EmployeeRequest request)
        {
            int currentUserId = GetCurrentUserId();
            string module = "Employee";

            if (!await HasPermission(currentUserId, module, PermissionType.Edit))
            {
                return new ObjectResult("You don't have permission to edit employee records.")
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }

            var success = await _employeeService.UpdateAsync(id, request);
            return success ? Ok("Updated successfully.") : NotFound("Employee not found.");
        }

        // 📄 GET BY ID
        [HttpGet("{id}")]
        // [Authorize(Roles = "SuperAdmin,Admin,User")]
        public async Task<IActionResult> GetById(int id)
        {
            int currentUserId = GetCurrentUserId();
            string module = "Employee";

            if (!await HasPermission(currentUserId, module, PermissionType.View))
            {
                return new ObjectResult("You don't have permission to view employee records.")
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }

            var employee = await _employeeService.GetByIdAsync(id);
            return employee != null ? Ok(employee) : NotFound("Employee not found.");
        }

        // 📃 GET ALL
        [HttpGet]
        // [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<IActionResult> GetAll()
        {
            int currentUserId = GetCurrentUserId();
            string module = "Employee";

            if (!await HasPermission(currentUserId, module, PermissionType.View))
            {
                return new ObjectResult("You don't have permission to view employee records.")
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }

            var list = await _employeeService.GetAllAsync();
            return Ok(list);
        }

        // ❌ DELETE
        [HttpDelete("{id}")]
        // [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            int currentUserId = GetCurrentUserId();
            string module = "Employee";

            if (!await HasPermission(currentUserId, module, PermissionType.Delete))
            {
                return new ObjectResult("You don't have permission to delete employee records.")
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }

            var result = await _employeeService.DeleteAsync(id);
            return result ? Ok("Deleted successfully.") : NotFound("Employee not found.");
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportEmployees()
        {
            var fileContent = await _employeeService.ExportEmployeesAsync();
            return File(fileContent,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Employees.xlsx");
        }

        [HttpPost("importley")]
        public async Task<IActionResult> ImportEmployees(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            using var stream = file.OpenReadStream();
            var summary = await _employeeService.ImportEmployeesAsync(stream);
            return Ok(summary);
        }


        // ✅ Permission Helper
        private async Task<bool> HasPermission(int userId, string module, PermissionType type)
        {
            Console.WriteLine($"Checking permission for user {userId} on module {module}");

            var perms = await _permissionService.GetByAdminAsync(userId);

            if (perms == null || !perms.Any())
            {
                Console.WriteLine("No permissions found for this user.");
                return false;
            }

            var modulePerm = perms.FirstOrDefault(p => p.ModuleName == module);

            if (modulePerm == null)
            {
                Console.WriteLine($"No permissions found for module {module}");
                return false;
            }

            Console.WriteLine($"Permission Type Check: {type}");

            return type switch
            {
                PermissionType.View => modulePerm.CanView,
                PermissionType.Create => modulePerm.CanCreate,
                PermissionType.Edit => modulePerm.CanEdit,
                PermissionType.Delete => modulePerm.CanDelete,
                _ => false
            };
        }

        private int GetCurrentUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            Console.WriteLine($"Claim value: {claim?.Value}");
            return claim != null ? int.Parse(claim.Value) : 0;
        }
    }
}
