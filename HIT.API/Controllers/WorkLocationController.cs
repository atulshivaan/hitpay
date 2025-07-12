using HIT.BLL.Interfaces;
using HIT.Common.DTOs.WorkLocation;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkLocationController : ControllerBase
    {
        private readonly IWorkLocationService _service;

        public WorkLocationController(IWorkLocationService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] WorkLocationRequest request)
        {
            int userId = 1; // Replace with actual logic to get user ID from token
            var result = await _service.CreateAsync(request, userId);
            if (result == null)
                return Conflict("Duplicate work location exists.");
            return Ok(result); // ✅ returns full WorkLocationResponse
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] WorkLocationRequest request)
        {
            int userId = 1; // Replace with actual logic
            bool updated = await _service.UpdateAsync(id, request, userId);
            if (!updated) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _service.GetAllAsync();
            return Ok(list);
        }
    }
}
