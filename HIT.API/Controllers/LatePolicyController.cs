using HIT.BLL.Interfaces.Policy.Late_Policy;
using HIT.Common.DTOs.Policy.LatePolicy;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LatePolicyController : ControllerBase
    {
        private readonly ILatePolicyService _latePolicyService;

        public LatePolicyController(ILatePolicyService latePolicyService)
        {
            _latePolicyService = latePolicyService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateLatePolicy([FromBody] LatePolicyMasterRequest dto)
        {
            if (dto == null)
                return BadRequest("Request body is null.");

            try
            {
                var response = await _latePolicyService.CreateLatePolicyAsync(dto);
                return Ok(new
                {
                    message = "Late Policy created successfully",
                    data = response
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error creating Late Policy",
                    error = ex.Message
                });
            }
        }
    }
}
