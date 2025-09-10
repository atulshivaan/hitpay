using HIT.BLL.Interfaces.Policy.Work_Type;
using HIT.Common.DTOs.Policy.Work_Type;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers
{
    

        [ApiController]
        [Route("api/[controller]")]
        public class EmploymentTypeController : ControllerBase
        {
            private readonly IEmploymentTypeMasterService _employmentTypeMasterService;
            public EmploymentTypeController(IEmploymentTypeMasterService employmentTypeMasterService)
            {
                _employmentTypeMasterService = employmentTypeMasterService;
            }
            [HttpPost("create")]
            public async Task<IActionResult> CreateEmploymentType([FromBody] EmploymentTypeMasterRequest dto)
            {
                if (dto == null)
                    return BadRequest("Request body is null.");
                try
                {
                    var createdResponse = await _employmentTypeMasterService.CreateEmploymentTypeAsync(dto);
                    return Ok(new
                    {
                        message = "Employment type added successfully",
                        data = createdResponse
                    });
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new
                    {
                        message = "Error creating Category ",
                        error = ex.Message
                    });
                }
            }

        }
    }
