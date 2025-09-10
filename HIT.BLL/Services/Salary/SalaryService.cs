using HIT.BLL.Interfaces.Salary;
using HIT.Common.DTOs.Salary;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.Salary;
using HIT.DAL.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Salary
{
    public class SalaryService : ISalaryService
    {
        private readonly ISalaryRepository _salaryRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IOrgComponentConfigRepository _configRepo;

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public SalaryService(ISalaryRepository salaryRepository,IHttpContextAccessor httpContextAccessor,ITokenHelper tokenHelper , IEmployeeRepository employeeRepository, IOrgComponentConfigRepository configRepo)
        {
            _salaryRepository = salaryRepository;
            _employeeRepository = employeeRepository;
            _configRepo = configRepo;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        public async Task<SalaryDetailsResponseDto> CreateSalaryAsync(SalaryDetailsRequestDto request)
        {
            int companyId = GetCurrentCompanyId();
            return await CreateOrUpdateSalaryAsync(request);
        }

        public async Task<SalaryDetailsResponseDto> UpdateSalaryAsync(SalaryDetailsRequestDto request)
        {
            return await CreateOrUpdateSalaryAsync(request);
        }

        public async Task<SalaryDetailsResponseDto> CreateOrUpdateSalaryAsync(SalaryDetailsRequestDto request)
        {
            try
            {
                var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId);
                if (employee == null)
                {
                    throw new Exception($"Employee with ID {request.EmployeeId} not found.");
                }

                var configs = await _configRepo.GetComponentConfigsByOrgAsync(employee.OrgId);
                var enabledComponents = configs
                    .Where(c => c.IsEnabled)
                    .Select(c => c.ComponentName)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                var allComponents = typeof(SalaryDetailsRequestDto).GetProperties()
                    .Where(p => p.PropertyType == typeof(decimal) || p.PropertyType == typeof(decimal?))
                    .Select(p => p.Name)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                var ignoredComponents = allComponents.Except(enabledComponents).ToList();

                var entity = MapToEntityWithFiltering(request, enabledComponents);
                var savedEntity = await _salaryRepository.InsertOrUpdateSalaryAsync(entity);
                var response = MapToResponseDto(savedEntity, ignoredComponents);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception("Error while saving salary details.", ex);
            }
        }
        public async Task<byte[]> ExportSalaryAsync(int employeeId, int year, int month)
        {
            var salaries = await _salaryRepository.GetSalaryByEmployeeAsync(employeeId, year, month);
            return ExcelHelper.ExportToExcel(salaries.ToList(), "SalaryDetails");
        }
        public async Task ImportSalaryAsync(Stream excelStream)
        {
            var salaryList = ExcelHelper.ImportFromExcel<SalaryEntity>(excelStream);
            foreach (var salary in salaryList)
            {
                await _salaryRepository.InsertOrUpdateSalaryAsync(salary);
            }
        }
        public async Task<SalaryDetailsResponseDto> GetSalaryByIdAsync(int salaryId)
        {
            try
            {
                int companyId = GetCurrentCompanyId(); // Extract tenant context
                var entity = await _salaryRepository.GetSalaryByIdAsync(salaryId, companyId);
                return MapToResponseDto(entity);
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching salary by ID.", ex);
            }
        }

        public async Task<IEnumerable<MonthYearDto>> GetSalaryPeriodsAsync(int employeeId)
        {
            var raw = await _salaryRepository.GetSalaryPeriodsByEmployeeAsync(employeeId);
            return raw.Select(r => new MonthYearDto { Month = r.Month, Year = r.Year });
        }

        public async Task<IEnumerable<SalaryDetailsResponseDto>> GetSalaryByEmployeeAsync(int employeeId, int year, int month)
        {
            try
            {
                var list = await _salaryRepository.GetSalaryByEmployeeAsync(employeeId, year, month);
                return list.Select(e => MapToResponseDto(e));
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching employee salary data.", ex);
            }
        }

        private SalaryEntity MapToEntityWithFiltering(SalaryDetailsRequestDto dto, HashSet<string> enabled)
        {
            return new SalaryEntity
            {
                EmployeeId = dto.EmployeeId,
                Month = dto.Month,
                Year = dto.Year,
                EmployeeCategory = dto.EmployeeCategory,

                BasicSalary = enabled.Contains("BasicSalary") ? dto.BasicSalary : 0,
                HRA = enabled.Contains("HRA") ? dto.HRA : 0,
                ConveyanceAllowance = enabled.Contains("ConveyanceAllowance") ? dto.ConveyanceAllowance : 0,
                FixedAllowance = enabled.Contains("FixedAllowance") ? dto.FixedAllowance : 0,
                Bonus = enabled.Contains("Bonus") ? dto.Bonus : 0,
                Arrears = enabled.Contains("Arrears") ? dto.Arrears : 0,
                OvertimeHours = enabled.Contains("OvertimeHours") ? dto.OvertimeHours : 0,
                OvertimeRate = enabled.Contains("OvertimeRate") ? dto.OvertimeRate : 0,
                LeaveEncashment = enabled.Contains("LeaveEncashment") ? dto.LeaveEncashment : 0,
                SpecialAllowance = enabled.Contains("SpecialAllowance") ? dto.SpecialAllowance : 0,

                PFEmployee = enabled.Contains("PFEmployee") ? dto.PFEmployee : 0,
                ESICEmployee = enabled.Contains("ESICEmployee") ? dto.ESICEmployee : 0,
                ProfessionalTax = enabled.Contains("ProfessionalTax") ? dto.ProfessionalTax : 0,
                TDS = enabled.Contains("TDS") ? dto.TDS : 0,
                LoanRepayment = enabled.Contains("LoanRepayment") ? dto.LoanRepayment : 0,
                OtherDeductions = enabled.Contains("OtherDeductions") ? dto.OtherDeductions : 0,

                AbsentDays = dto.AbsentDays,
                TotalWorkingDays = dto.TotalWorkingDays,
                Status = dto.Status,
                PaymentDate = dto.PaymentDate
            };
        }

        private SalaryDetailsResponseDto MapToResponseDto(SalaryEntity entity, List<string>? ignoredComponents = null)
        {
            return new SalaryDetailsResponseDto
            {
                SalaryId = entity.SalaryId,
                EmployeeId = entity.EmployeeId,
                Month = entity.Month,
                Year = entity.Year,
                EmployeeCategory = entity.EmployeeCategory,
                BasicSalary = entity.BasicSalary,
                HRA = entity.HRA,
                ConveyanceAllowance = entity.ConveyanceAllowance,
                FixedAllowance = entity.FixedAllowance,
                Bonus = entity.Bonus,
                Arrears = entity.Arrears,
                OvertimeHours = entity.OvertimeHours,
                OvertimeRate = entity.OvertimeRate,
                OvertimeAmount = entity.OvertimeAmount,
                LeaveEncashment = entity.LeaveEncashment,
                SpecialAllowance = entity.SpecialAllowance,
                PFEmployee = entity.PFEmployee,
                ESICEmployee = entity.ESICEmployee,
                ProfessionalTax = entity.ProfessionalTax,
                TDS = entity.TDS,
                LoanRepayment = entity.LoanRepayment,
                OtherDeductions = entity.OtherDeductions,
                AbsentDays = entity.AbsentDays,
                TotalWorkingDays = entity.TotalWorkingDays,
                Status = entity.Status,
                PaymentDate = entity.PaymentDate,
                GrossEarnings = entity.GrossEarnings,
                TotalDeductions = entity.TotalDeductions,
                NetSalary = entity.NetSalary,
                CTC = entity.CTC,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt ?? DateTime.MinValue,
                IgnoredComponents = ignoredComponents
            };
        }
        public async Task<byte[]> ExportAllSalariesAsync()
        {
            int companyId = GetCurrentCompanyId();
            var salaries = await _salaryRepository.GetAllSalariesByCompanyAsync(companyId);
            return ExcelHelper.ExportToExcel(salaries.ToList(), "AllSalaries");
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
