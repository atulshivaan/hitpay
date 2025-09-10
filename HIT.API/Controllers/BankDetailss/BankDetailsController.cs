using HIT.BLL.Interfaces.BankDetailss;
using HIT.Common.DTOs.BankDetailss;
using Microsoft.AspNetCore.Mvc;


namespace HIT.API.Controllers.BankDetailss
{
    [ApiController]
    [Route("api/[controller]")]
    public class BankDetailsController :ControllerBase
    {

        private readonly IBankDetailService _bankDetailService;
        public BankDetailsController(IBankDetailService bankDetailService)
        {
            _bankDetailService = bankDetailService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBankDetails([FromBody]  BankDetailsRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(new
                    {
                        message = "Invalid Request data"
                    });
                }
                var result = await _bankDetailService.CreateBankDetails(request);
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Bank Details created successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Something went wrong. Please try again later.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetAllBankDetailss()
        {
            try
            {
                var result = await _bankDetailService.GetAllBankDetailsAsync();
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Bank Details fetched successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Something went wrong. Please try again later.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
    }
}
