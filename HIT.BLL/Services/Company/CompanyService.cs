using HIT.BLL.Interfaces.Company;
using HIT.Common.DTOs.Company;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.Company;
using HIT.DAL.Interfaces.ModuleMaster;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Company
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _repository;
        private readonly IUserRepository _userRepository;
        private readonly IModuleRepository _moduleRepository;
        private readonly IPermissionRepository _permissionRepository;

        public CompanyService(
            ICompanyRepository repository,
            IUserRepository userRepository,
            IModuleRepository moduleRepository,
            IPermissionRepository permissionRepository)
        {
            _repository = repository;
            _userRepository = userRepository;
            _moduleRepository = moduleRepository;
            _permissionRepository = permissionRepository;
        }

        public async Task<CompanyMasterResponse> CreateCompanyAsync(CompanyMasterRequest model, string createdBy)
        {
            try
            {
                if (model == null)
                    throw new ArgumentNullException(nameof(model));

                // 1. Create the company
                var companyModel = new DAL.Models.Company.CompanyMaster
                {
                    CompanyName = model.CompanyName,
                    CompanyCode = model.CompanyCode,
                    CreatedBy = createdBy,
                    CreatedAt = DateTime.UtcNow
                };

                var newCompanyId = await _repository.CreateCompanyAsync(companyModel);

                // 2. Find the user who created it
                var user = await _userRepository.GetByEmailAsync(createdBy);
                if (user != null)
                {
                    // 3. Update user's CompanyId
                    user.CompanyId = newCompanyId;
                    var user1 = await _userRepository.GetByEmailOrPhoneAsync(createdBy);

                    // 4. Grant all module permissions for this company
                    var modules = await _moduleRepository.GetAllAsync(newCompanyId);

                    foreach (var module in modules)
                    {
                        var permission = new DAL.Models.Permission
                        {
                            AdminUserId = user.Id,
                            ModuleId = module.ModuleId,
                            CanView = true,
                            CanCreate = true,
                            CanEdit = true,
                            CanDelete = true,
                            CreatedBy = createdBy,
                            CompanyId = newCompanyId,
                            CreatedAt = DateTime.UtcNow
                        };

                        await _permissionRepository.CreateAsync(permission);
                    }
                }

                // 5. Return response
                return new CompanyMasterResponse
                {
                    CompanyId = newCompanyId,
                    CompanyName = companyModel.CompanyName,
                    CompanyCode = companyModel.CompanyCode,
                    CreatedBy = companyModel.CreatedBy,
                    CreatedAt = companyModel.CreatedAt
                };
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the company.", ex);
            }
        }

        public async Task<IEnumerable<CompanyMasterResponse>> GetAllCompaniesAsync()
        {
            try
            {
                var companies = await _repository.GetAllCompaniesAsync();
                return companies.Select(c => new CompanyMasterResponse
                {
                    CompanyId = c.CompanyId,
                    CompanyName = c.CompanyName,
                    CompanyCode = c.CompanyCode,
                    CreatedAt = c.CreatedAt,
                    CreatedBy = c.CreatedBy
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving companies.", ex);
            }
        }

        public async Task<CompanyMasterResponse?> GetCompanyByIdAsync(int id)
        {
            try
            {
                var company = await _repository.GetCompanyByIdAsync(id);
                if (company == null) return null;

                return new CompanyMasterResponse
                {
                    CompanyId = company.CompanyId,
                    CompanyName = company.CompanyName,
                    CompanyCode = company.CompanyCode,
                    CreatedAt = company.CreatedAt,
                    CreatedBy = company.CreatedBy
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving the company with ID {id}.", ex);
            }
        }
    }
}
