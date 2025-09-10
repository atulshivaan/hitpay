using HIT.BLL.Interfaces.Company;
using HIT.Common.DTOs.Company;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HIT.API.Controllers.Company
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _companyService;

        public CompanyController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        // POST: api/Company/create
        [HttpPost("create")]
        public async Task<IActionResult> CreateCompanyAsync([FromBody] CompanyMasterRequest model)
        {
            try
            {
                if (model == null)
                    return BadRequest("Company data is required.");

                string createdBy = User.Identity?.IsAuthenticated == true
                    ? (User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                       ?? User.Identity?.Name
                       ?? User.FindFirst(ClaimTypes.Email)?.Value
                       ?? "System")
                    : "TestUser";

                var response = await _companyService.CreateCompanyAsync(model, createdBy);
                return Created($"/api/Company/{response.CompanyId}", response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error creating company",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        // GET: api/Company
        [HttpGet]
        public async Task<IActionResult> GetAllCompaniesAsync()
        {
            try
            {
                var companies = await _companyService.GetAllCompaniesAsync();
                return Ok(companies);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error retrieving companies",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        // GET: api/Company/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCompanyByIdAsync(int id)
        {
            try
            {
                var company = await _companyService.GetCompanyByIdAsync(id);
                if (company == null)
                    return NotFound(new { message = $"Company with ID {id} not found." });

                return Ok(company);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = $"Error retrieving company with ID {id}",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
    }
}
