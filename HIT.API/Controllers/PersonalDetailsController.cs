using HIT.BLL.Interfaces.Employee;
using HIT.Common.DTOs.Employee;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonalDetailsController : ControllerBase
    {
        private readonly IPersonalDetailsService _service;

        public PersonalDetailsController(IPersonalDetailsService service)
        {
            _service = service;
        }

        [HttpPost("save")]
        public async Task<IActionResult> SavePersonalDetails([FromBody] EmployeePersonalDetailsRequest request)
        {
            if (request == null || request.EmployeeId <= 0)
                return BadRequest("Invalid personal details.");

            var result = await _service.SavePersonalDetailsAsync(request);

            return result
                ? Ok(request) // 👈 Return the same object that was passed in
                : StatusCode(500, "Something went wrong while saving.");
        }

        // GET: api/PersonalDetails/{employeeId}
        [HttpGet("{employeeId}")]
        public async Task<IActionResult> GetPersonalDetails(int employeeId)
        {
            if (employeeId <= 0)
                return BadRequest("Invalid Employee ID.");

            var data = await _service.GetPersonalDetailsAsync(employeeId);
            return data != null
                ? Ok(data)
                : NotFound("Personal details not found.");
        }
    }
}
