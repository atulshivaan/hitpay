using HIT.BLL.Interfaces.ApprovalEngine;
using HIT.Common.DTOs.ApprovalEngine;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HIT.API.Controllers.ApprovalEngine
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApprovalMasterController :ControllerBase
    {
        private readonly IApprovalMasterService _approvalmasterservice;

        public ApprovalMasterController(IApprovalMasterService approvalmasterservice)
        {
            _approvalmasterservice = approvalmasterservice;
        }

        [HttpPost]
        public async Task<IActionResult> CreateApprovalMasterAsync([FromBody] ApprovalMasterRequest request)
        {
           
            try
            {
                if (request == null)
                {
                    return BadRequest(new { Message = "Invalid request data" });

                }
                var result = await _approvalmasterservice.CreateApprovalMaster(request);
                return Ok(new
                {
                    status = 201,
                    message = "Approval master created successfully",
                    data = result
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
        public async Task<IActionResult>GetAllApprovalMaster()
        {
            try
            {
                var approvalMaster = await _approvalmasterservice.GetAllApprovalMasters();
                return Ok(new
                {
                    status = 200,
                    message = "Status Fetched Succesfully",
                    data = approvalMaster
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
