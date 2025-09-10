using HIT.BLL.Interfaces;
using HIT.BLL.Services;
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
            
            var result = await _service.CreateAsync(request);
            return Ok(result);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            int companyId = _service.GetCurrentCompanyId();
            var result = await _service.GetByIdAsync(id, companyId);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            int companyId = _service.GetCurrentCompanyId();
            var list = await _service.GetAllAsync(companyId);
            return Ok(list);
        }

        [HttpPost("import")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ImportFromExcel([FromForm] WorkLocationImportRequest request)
        {
            if (request.File == null || request.File.Length == 0)
                return BadRequest("No file uploaded.");

            int companyId = _service.GetCurrentCompanyId();
            using var stream = request.File.OpenReadStream();
            var result = await _service.ImportFromExcelAsync(stream, companyId);

            return Ok(result);
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportToExcel()
        {
            int companyId = _service.GetCurrentCompanyId();
            var file = await _service.ExportToExcelAsync(companyId);
            return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "WorkLocations.xlsx");
        }
    }
}
