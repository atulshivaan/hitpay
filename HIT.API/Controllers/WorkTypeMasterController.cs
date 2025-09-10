using DocumentFormat.OpenXml.Office2010.Excel;
using HIT.BLL.Interfaces.Policy.Work_Type;
using HIT.Common.DTOs.Policy.Work_Type;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkTypeMasterController : ControllerBase
    {
        private readonly IWorkTypeMasterService _workTypeService;

        public WorkTypeMasterController(IWorkTypeMasterService workTypeService)
        {
            _workTypeService = workTypeService;
        }

        // 🔹 Create a new WorkType
        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> CreateWorkTypeAsync([FromBody] WorkTypeMasterRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var createdWorkType = await _workTypeService.CreateWorkTypeAsync(request);
                
                    return Ok(new
                    {
                        message = "Work Type Master successfully creating",
                        data = createdWorkType
                    });
               
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error creating WorkTypeMaster", details = ex.Message });
            }
        }
    }
}
