using HIT.BLL.Services;
using HIT.Common.DTOs.Permission;
using Microsoft.AspNetCore.Mvc;
using HIT.BLL.Interfaces;
namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PermissionController : ControllerBase
    {
        private readonly IPermissionService _service;

        public PermissionController(IPermissionService service)
        {
            _service = service;
        }
        [HttpPost("set")]
        public async Task<IActionResult> SetPermission([FromBody] PermissionRequest request)
        {
            var response = await _service.CreateOrUpdateAsync(request);
            return response.Id > 0
                ? Ok(new { Success = true, Id = response.Id })
                : BadRequest("Failed to set permission");
        }

        [HttpGet("admin/{adminUserId}")]
        public async Task<IActionResult> GetPermissions(int adminUserId)
        {
            var list = await _service.GetByAdminAsync(adminUserId);
            return Ok(list);
        }
    }
}
