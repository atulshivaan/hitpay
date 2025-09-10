using HIT.BLL.Interfaces.Policy.AttendancePolicy;
using HIT.Common.DTOs.Policy.AttendancePolicy;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendancePolicyController :ControllerBase
    {
        private readonly IAttendancePolicyService attendancePolicy;

        public AttendancePolicyController(IAttendancePolicyService attendancePolicy)
        {
            this.attendancePolicy = attendancePolicy;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAttendencePolicyAsync([FromBody] AttendancePolicyRequest dto)
        {
            if(dto == null)
            {
                return BadRequest("Request body is null.");

            }
            try
            {
                var response = await attendancePolicy.CreateAttendencePolicyAsync(dto);
                return Ok(new
                {
                    message="Attendece Ploicy is created suceesfully",
                    data = response
                });
            }
            catch (Exception ex)
            {
                // TODO: log exception properly
                return StatusCode(500, new
                {
                    message = "Error creating Payment Adjustment",
                    error = ex.Message
                });
            }
        }
    }
}
