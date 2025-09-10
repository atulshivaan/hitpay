using HIT.BLL.Interfaces.Policy.Work_Type;
using HIT.Common.DTOs.Policy.Work_Type;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkNatureMasterController: ControllerBase
    {
        private readonly IWorkNatureMasterService _workNatureMasterService;
        public WorkNatureMasterController(IWorkNatureMasterService workNatureMasterService)
        {
            _workNatureMasterService = workNatureMasterService;
        }
        [HttpPost("create")]
        public async Task<IActionResult> CreateWorkNatureAsync([FromBody] WorkNatureMasterRequest dto)
        {
            if (dto == null)
                return BadRequest("Request body is null.");
            try
            {
                var createdResponse = await _workNatureMasterService.CreateWorkNatureAsync(dto);
                return Ok(new
                {
                    message = "Work Nature created successfully",
                    data = createdResponse
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error creating Work Nature ",
                    error = ex.Message
                });
            }

        }
    }
}
