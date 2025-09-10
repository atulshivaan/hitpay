using HIT.BLL.Interfaces.ApprovalEngine;
using HIT.Common.DTOs.ApprovalEngine;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.ApplyLeave;
using HIT.DAL.Models.ApprovalEngine;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.ApprovalEngine
{
    public class GenericRequestService :IGenericRequestService
    {
        private readonly IGenericRequestRepository _genericRequestRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public GenericRequestService(IGenericRequestRepository genericRequestRepository, IHttpContextAccessor httpContextAccessor, ITokenHelper tokenHelper)
        {
            _genericRequestRepository = genericRequestRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        public async Task<GenericRequestMasterResponse> CreateGenericRequestAsync(GenericRequestMasterRequest genericRequestMasterRequest)
        {
            try
            {
               
                int companyId = GetCurrentCompanyId();
                var userIdClaim = _httpContextAccessor.HttpContext?.User?
                    .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                    throw new UnauthorizedAccessException("User ID not found in token or invalid.");
                var model = new GenericRequestMaster
                {
                    RequestTypeId = genericRequestMasterRequest.RequestTypeId,
                    EmployeeId = userId,
                    CompanyId = companyId,
                    StatusId = genericRequestMasterRequest.StatusId,
                    CreatedOn = genericRequestMasterRequest.CreatedOn,
                    IsActive = genericRequestMasterRequest.IsActive,
                };
                var genericrequestId = await _genericRequestRepository.CreateGeneraicMastersync(model);
                return new GenericRequestMasterResponse
                {
                    GenericRequestId = genericrequestId,
                    RequestTypeId = model.RequestTypeId,
                    CompanyId=model.CompanyId,
                    EmployeeId = userId,
                    StatusId = model.StatusId,
                    CreatedOn = genericRequestMasterRequest.CreatedOn,
                    IsActive = genericRequestMasterRequest.IsActive,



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


        public async Task<List<GenericRequestMasterResponse>> GetAllGenericRequestsAsync()
        {
            try
            {
                var genericRequest = await _genericRequestRepository.GetAllGenericRequestMastersAsync();
                return genericRequest?.Select(MapToResponse).ToList();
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
        private GenericRequestMasterResponse MapToResponse(GenericRequestMaster model)
        {
            return new GenericRequestMasterResponse
            {
                GenericRequestId = model.GenericRequestId,
                RequestTypeId = model.RequestTypeId,
                EmployeeId = model.EmployeeId,
                CompanyId = model.CompanyId,
                StatusId = model.StatusId,
                CreatedOn = model.CreatedOn,
                IsActive = model.IsActive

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
