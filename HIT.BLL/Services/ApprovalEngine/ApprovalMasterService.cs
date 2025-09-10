using HIT.BLL.Interfaces.ApprovalEngine;
using HIT.Common.DTOs.ApprovalEngine;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.ApprovalEngine;
using HIT.DAL.Models.ApprovalEngine;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.ApprovalEngine
{
    public class ApprovalMasterService :IApprovalMasterService
    {

        private readonly IApprovalMasterRepository _repo;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public ApprovalMasterService(IApprovalMasterRepository repo, IHttpContextAccessor httpContextAccessor, ITokenHelper tokenHelper)
        {
            _repo = repo;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }


        public async Task<ApprovalMasterResponse> CreateApprovalMaster(ApprovalMasterRequest request)
        {

            try
            {
                int companyId = GetCurrentCompanyId();
                var model = new DAL.Models.ApprovalEngine.ApprovalMasterModel
                {
                    GenericRequestId = request.GenericRequestId,
                    ApproverId = request.ApproverId,
                    StatusId = request.StatusId,
                    Comments = request.Comments,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true,
                    CompanyId = companyId
                };
                var ApprovalId = await _repo.CreateApprovalMasterAsync(model);

                return new ApprovalMasterResponse
                {
                    ApprovalId = ApprovalId,
                    GenericRequestId = request.GenericRequestId,
                    ApproverId = request.ApproverId,
                    StatusId = request.StatusId,
                    Comments = request.Comments,
                    CreatedOn = request.CreatedOn,
                    IsActive = request.IsActive,
                    CompanyId = companyId
                };
            }
            catch (Exception ex)
            {

                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                throw; // rethrow so middleware can return 500
            }
        }

       
        public async Task<List<ApprovalMasterResponse>> GetAllApprovalMasters()
        {
            try
            {
                var approvalMaster = await _repo.GetAllApprovalMastersAsync();
                return approvalMaster?.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                throw;
            }
        }
        private ApprovalMasterResponse MapToResponse(ApprovalMasterModel model)
        {
            return new ApprovalMasterResponse
            {
                ApprovalId = model.ApproverId,
                GenericRequestId = model.GenericRequestId,
                ApproverId = model.ApproverId,
                StatusId = model.StatusId,
                Comments = model.Comments,
                CreatedOn = model.CreatedOn,
                IsActive = model.IsActive,
                CompanyId = model.CompanyId
            };
        }













        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);

            // Debug logging for claims
            var claims = _httpContextAccessor.HttpContext?.User?.Claims;
            if (claims != null)
            {
                Console.WriteLine("[DEBUG] Claims in HttpContext:");
                foreach (var c in claims)
                    Console.WriteLine($"{c.Type} = {c.Value}");
            }

            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

            return companyId.Value;
        }
    }
}
