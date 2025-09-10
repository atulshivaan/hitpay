using HIT.BLL.Interfaces.Policy.Work_Type;
using HIT.Common.DTOs.Policy.Work_Type;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]

    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        [HttpPost("create")]
        public async Task<IActionResult> CreateCategoryAsync([FromBody] CategoryMasterRequest dto)
        {
            if (dto == null)
                return BadRequest("Request body is null.");
            try
            {
                var createdResponse = await _categoryService.CreateCategoryAsync(dto);
                return Ok(new
                {
                    message = "Category created successfully",
                    data = createdResponse
                });
            }
            catch (Exception ex)
            {
                // TODO: log exception properly
                return StatusCode(500, new
                {
                    message = "Error creating Category ",
                    error = ex.Message
                });
            }


        }
    }


}