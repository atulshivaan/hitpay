using HIT.BLL.Interfaces.ApprovalEngine;
using HIT.BLL.Interfaces.EmployeeLeave;
using HIT.BLL.Interfaces.RoleListMaster;
using HIT.BLL.Interfaces.ApprovalMaster;
using HIT.Common.DTOs.ApprovalEngine;
using HIT.Common.DTOs.EmployeeLeave;
using HIT.Common.DTOs.RoleListMaster;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.ApplyLeave;
using HIT.DAL.Models.ApplyLeave;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.EmployeeLeave
{
    public class EmployeeLeaveService : IEmployeeLeaveService
    {
        private readonly IEmployeeLeaveRepository _employeeLeaveRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        private readonly IGenericRequestService _genericRequestService;
        private readonly IApprovalMasterService _approvalMasterService;

        private readonly IEmployeeRoleMappingService _employeeRoleMappingService;
        private readonly IApprovalRuleService _approvalRuleService;
        private readonly IApprovalRuleRoleService _approvalRuleRoleService;
        private readonly IRequestTypeMasterService _requestTypeMasterService;

        // Status constants (map to your StatusMaster values)
        private const int STATUS_PENDING = 1; // "Pending"

        public EmployeeLeaveService(
            IEmployeeLeaveRepository employeeLeaveRepository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper,
            IGenericRequestService genericRequestService,
            IApprovalMasterService approvalMasterService,
            IEmployeeRoleMappingService employeeRoleMappingService,
            IApprovalRuleService approvalRuleService,
            IApprovalRuleRoleService approvalRuleRoleService,
            IRequestTypeMasterService requestTypeMasterService)
        {
            _employeeLeaveRepository = employeeLeaveRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;

            _genericRequestService = genericRequestService;
            _approvalMasterService = approvalMasterService;

            _employeeRoleMappingService = employeeRoleMappingService;
            _approvalRuleService = approvalRuleService;
            _approvalRuleRoleService = approvalRuleRoleService;
            _requestTypeMasterService = requestTypeMasterService;
        }

        public async Task<EmployeeLeaveResponse> CreateEmployeeApplyLeave(EmployeeLeaveRequest request)
        {
            try
            {
                // Basic validation
                if (string.IsNullOrWhiteSpace(request.LeaveName))
                    throw new ArgumentException("Leave name is required.");

                int companyId = GetCurrentCompanyId();
                int currentUserId = GetCurrentUserId(); // from token (NameIdentifier)

                // Persist Leave
                var leaveEntity = new EmployeeLeaveMaster
                {
                    EmployeeId = request.EmployeeId,
                    CompanyId = companyId,
                    LeaveTypeId = request.LeaveTypeId,
                    LeaveName = request.LeaveName,
                    LeaveCode = request.LeaveCode,
                    FromDate = request.FromDate,
                    ToDate = request.ToDate,
                    Reason = request.Reason,
                    Status = "Pending",
                    ApprovedBy = null,
                    SubmittedBy = currentUserId,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedOn = DateTime.UtcNow
                };

                int applyLeaveId = await _employeeLeaveRepository.CreateEmployeeApplyLeaveAsync(leaveEntity);

                if (request.CustomApproverIds != null && request.CustomApproverIds.Any())
                {
                    foreach (var approverId in request.CustomApproverIds.Distinct())
                    {
                        await _employeeLeaveRepository.AddApproverMappingAsync(applyLeaveId, approverId);
                    }
                }
                // Resolve RequestTypeId for "Leave"
                int requestTypeId = await ResolveRequestTypeIdAsync(companyId, "Leave", "LEAVE");

                // Create Generic Request (master)
                var genericReq = await _genericRequestService.CreateGenericRequestAsync(new GenericRequestMasterRequest
                {
                    RequestTypeId = requestTypeId,
                    StatusId = STATUS_PENDING,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                });

                // Determine approvers:
                // 1) Load Approval Rule for "Leave"
                var rules = await _approvalRuleService.GetAllAprovalRuleAsync();
                var leaveRule = rules
                    .Where(r => r.CompanyId == companyId)
                    .FirstOrDefault(r => string.Equals(r.RequestType, "Leave", StringComparison.OrdinalIgnoreCase));

                if (leaveRule == null)
                    throw new InvalidOperationException("Approval Rule for 'Leave' is not configured.");

                // 2) If AllowCustomApprover and request has CustomApproverIds -> use them (override)
                var finalApproverIdsOrdered = new List<(int approverId, int sequence)>();

                if (leaveRule.AllowCustomApprover &&
                    request.CustomApproverIds != null &&
                    request.CustomApproverIds.Any())
                {
                    int seq = 1;
                    foreach (var approverId in request.CustomApproverIds.Distinct())
                        finalApproverIdsOrdered.Add((approverId, seq++));
                }
                else
                {
                    // 3) Else resolve chain from ApprovalRuleRoles
                    var ruleRoles = await _approvalRuleRoleService.GetAllAprovalRuleAsync();
                    var rolesForRule = ruleRoles
                        .Where(x => x.CompanyId == companyId && x.RuleId == leaveRule.RuleId)
                        .OrderBy(x => x.SequenceOrder)
                        .ToList();

                    if (!rolesForRule.Any())
                        throw new InvalidOperationException("No role sequence configured for the 'Leave' approval rule.");

                    // Load all role mappings once
                    var roleMappings = await _employeeRoleMappingService.GetAllEmployeeRoleMappingsByEmployeeAsync();

                    foreach (var rr in rolesForRule)
                    {
                        // People in this role (in this company)
                        var approversInRole = roleMappings
                            .Where(m => m.CompanyId == companyId && m.RoleId == rr.RoleId)
                            .Select(m => m.EmployeeId)
                            .Distinct()
                            .ToList();

                        // If a role has no mapped approvers, you can decide to:
                        // - skip silently, or
                        // - throw. Here we throw to surface misconfiguration.
                        if (!approversInRole.Any())
                            throw new InvalidOperationException($"No approvers mapped for RoleId={rr.RoleId} (Sequence={rr.SequenceOrder}).");

                        foreach (var approverId in approversInRole)
                            finalApproverIdsOrdered.Add((approverId, rr.SequenceOrder));
                    }
                }

                // Clean up approver list:
                // - de-duplicate while preserving lowest sequence
                // - prevent self-approval (applicant cannot approve own request)
                var dedup = finalApproverIdsOrdered
                    .Where(t => t.approverId != request.EmployeeId) // avoid self approval
                    .GroupBy(t => t.approverId)
                    .Select(g => (approverId: g.Key, sequence: g.Min(x => x.sequence)))
                    .OrderBy(x => x.sequence)
                    .ThenBy(x => x.approverId)
                    .ToList();

                if (!dedup.Any())
                    throw new InvalidOperationException("No valid approvers resolved for this request.");

                // Create ApprovalMaster rows
                foreach (var (approverId, _sequence) in dedup)
                {
                    await _approvalMasterService.CreateApprovalMaster(new ApprovalMasterRequest
                    {
                        GenericRequestId = genericReq.GenericRequestId,
                        ApproverId = approverId,
                        StatusId = STATUS_PENDING,
                        Comments = null,
                        CreatedOn = DateTime.UtcNow,
                        IsActive = true
                    });
                }

                // Return DTO
                return new EmployeeLeaveResponse
                {
                    ApplyLeaveId = applyLeaveId,
                    EmployeeId = request.EmployeeId,
                    CompanyId = companyId,
                    LeaveTypeId = request.LeaveTypeId,
                    LeaveName = request.LeaveName,
                    LeaveCode = request.LeaveCode,
                    FromDate = request.FromDate,
                    ToDate = request.ToDate,
                    Reason = request.Reason,
                    Status = "Pending",
                    SubmittedBy = currentUserId,
                    CreatedOn = leaveEntity.CreatedOn,
                    UpdatedOn = leaveEntity.UpdatedOn
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] CreateEmployeeApplyLeave failed:");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }
                throw;
            }
        }

        public async Task<List<EmployeeLeaveResponse>> GetAllEmployeeLeaves()
        {
            try
            {
                var applied = await _employeeLeaveRepository.GetAllEmployeeApplyLeaveAsync();
                return applied?.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetAllEmployeeLeaves failed:");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                throw;
            }
        }

        // ----------------- Helpers -----------------

        private EmployeeLeaveResponse MapToResponse(EmployeeLeaveMaster model)
        {
            return new EmployeeLeaveResponse
            {
                ApplyLeaveId = model.ApplyLeaveId,
                EmployeeId = model.EmployeeId,
                CompanyId = model.CompanyId,
                LeaveTypeId = model.LeaveTypeId,
                LeaveName = model.LeaveName,
                LeaveCode = model.LeaveCode,
                FromDate = model.FromDate,
                ToDate = model.ToDate,
                Reason = model.Reason,
                Status = model.Status,
                ApprovedBy = model.ApprovedBy,
                SubmittedBy = model.SubmittedBy,
                CreatedOn = model.CreatedOn,
                UpdatedOn = model.UpdatedOn
            };
        }

        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

            return companyId.Value;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }

        private async Task<int> ResolveRequestTypeIdAsync(int companyId, string typeName, string typeCodeFallback = null)
        {
            var types = await _requestTypeMasterService.GetAllRequestTypesAsync();

            // Prefer exact name match
            var byName = types.FirstOrDefault(t =>
                t.CompanyId == companyId &&
                t.RequestTypeName.Equals(typeName, StringComparison.OrdinalIgnoreCase));

            if (byName != null) return byName.RequestTypeId;

            // Try code fallback (e.g., "LEAVE")
            if (!string.IsNullOrWhiteSpace(typeCodeFallback))
            {
                var byCode = types.FirstOrDefault(t =>
                    t.CompanyId == companyId &&
                    string.Equals(t.RequestTypeCode, typeCodeFallback, StringComparison.OrdinalIgnoreCase));
                if (byCode != null) return byCode.RequestTypeId;
            }

            // As a last resort, pick any matching by name regardless of company (multi-tenant bootstrap)
            var anyName = types.FirstOrDefault(t =>
                t.RequestTypeName.Equals(typeName, StringComparison.OrdinalIgnoreCase));

            if (anyName != null) return anyName.RequestTypeId;

            throw new InvalidOperationException($"RequestType '{typeName}' not configured for company {companyId}.");
        }
    }
}
