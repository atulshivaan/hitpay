using HIT.BLL.Interfaces;
using HIT.Common.DTOs.Department;
using HIT.Common.DTOs.Employee;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.Company;
using HIT.DAL.Models;
using HIT.DAL.Models.EmployeeEntity;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace HIT.BLL.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repo;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly IEmailService _emailService;
        private readonly IDepartmentRepository _deptRepo;
        private readonly IPayScheduleRepository _payScheduleRepo;
        private readonly IDesignationRepository _designationRepo;
        private readonly IWorkLocationRepository _locationRepo;
        private readonly ICompanyRepository _companyRepo;

        public EmployeeService(
            IEmployeeRepository repo,
            IEmailService emailService,
            IDepartmentRepository deptRepo,
            IDesignationRepository designationRepo,
            IWorkLocationRepository locationRepo,
            IPayScheduleRepository payScheduleRepository,
            ICompanyRepository companyRepo,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper)
        {
            _repo = repo;
            _emailService = emailService;
            _deptRepo = deptRepo;
            _designationRepo = designationRepo;
            _locationRepo = locationRepo;
           _payScheduleRepo = payScheduleRepository;
            _companyRepo = companyRepo;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        public async Task<int> CreateAsync(EmployeeRequest request)
        {
            int companyId = GetCurrentCompanyId();

            // Check if WorkEmail or EmployeeCode already exists in the company
            var existingEmployees = await _repo.GetAllByCompanyIdAsync(companyId);
            if (existingEmployees.Any(e =>
                e.WorkEmail.Equals(request.WorkEmail, StringComparison.OrdinalIgnoreCase) ||
                e.EmployeeCode.Equals(request.EmployeeCode, StringComparison.OrdinalIgnoreCase)))
            {
                throw new EmployeeAlreadyExistsException("An employee with the same Email or Employee Code already exists.");
            }

            var model = MapToModel(request, companyId);
            int employeeId = await _repo.CreateAsync(model);

            if (request.PortalAccessEnabled)
                await SendSetupEmailAsync(request.WorkEmail, request.FullName, employeeId);

            return employeeId;
        }

        // Custom exception class (add inside the same namespace at the bottom)
        public class EmployeeAlreadyExistsException : Exception
        {
            public EmployeeAlreadyExistsException(string message) : base(message) { }
        }

        public async Task<bool> UpdateAsync(int id, EmployeeRequest request)
        {
            int companyId = GetCurrentCompanyId();
            var model = MapToModel(request,companyId);
            model.Id = id;
            model.CompanyId = GetCurrentCompanyId(); // Ensure updated record has correct company
            return await _repo.UpdateAsync(model);
        }

        public async Task<EmployeeResponse?> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            return data == null ? null : MapToResponse(data);
        }

        public async Task<List<EmployeeResponse>> GetAllAsync()
        {
            int companyId = GetCurrentCompanyId();
            var list = await _repo.GetAllByCompanyIdAsync(companyId);
            return list.Select(MapToResponse).ToList();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }

        public async Task<EmployeeImportSummary> ImportAsync(List<EmployeeImportRequest> list)
        {
            var summary = new EmployeeImportSummary { TotalProcessed = list.Count };
            int companyId = GetCurrentCompanyId(); // get once

            // Get existing employees for this company to avoid duplicates
            var existingEmployees = await _repo.GetAllByCompanyIdAsync(companyId);

            foreach (var item in list)
            {
                // Skip if email or code already exists
                if (existingEmployees.Any(e =>
                    e.WorkEmail.Equals(item.WorkEmail, StringComparison.OrdinalIgnoreCase) ||
                    e.EmployeeCode.Equals(item.EmployeeCode, StringComparison.OrdinalIgnoreCase)))
                {
                    summary.SkippedDuplicates.Add(item.WorkEmail);
                    continue;
                }

                // Department
                var dept = await _deptRepo.GetByNameAsync(item.DepartmentName, companyId);
                if (dept == null)
                {
                    int deptId = await _deptRepo.CreateAsync(new Department { Name = item.DepartmentName }, companyId);
                    dept = await _deptRepo.GetByIdAsync(deptId, companyId);
                    summary.CreatedDepartments.Add(item.DepartmentName);
                }

                // Designation
                var desig = await _designationRepo.GetByTitleAsync(item.DesignationTitle, companyId);
                if (desig == null)
                {
                    int desigId = await _designationRepo.CreateAsync(new Designation
                    {
                        Title = item.DesignationTitle,
                        CompanyId = companyId // ✅ assign companyId here
                    });
                    desig = await _designationRepo.GetByIdAsync(desigId);
                    summary.CreatedDesignations.Add(item.DesignationTitle);
                }

                // Work Location
                var location = await _locationRepo.GetByNameAsync(item.WorkLocationName, companyId);
                if (location == null)
                {
                    int locId = await _locationRepo.CreateAsync(new WorkLocation
                    {
                        Name = item.WorkLocationName,
                        AddressLine1 = "NA",
                        City = "NA",
                        State = "NA",
                        PinCode = "000000",
                        CompanyId = companyId // ✅ assign companyId here
                    });
                    location = await _locationRepo.GetByIdAsync(locId);
                    summary.CreatedWorkLocations.Add(item.WorkLocationName);
                }
                //pay schedule

                var paySchedule = await _payScheduleRepo.GetByNameAsync(item.PayScheduleName, companyId);
                if (paySchedule == null)
                {
                    int payId = await _payScheduleRepo.CreateAsync(new PaySchedule
                    {
                        Name = item.PayScheduleName,
                        WorkWeekDays = new List<string>(), // default or derive from item
                        SalaryBasedOn = "Fixed", // or map from item
                        OrganizationWorkingDays = 30, // default or map from item
                        PayOnType = "SpecificDay", // or derive
                        SpecificPayDay = 1, // default to 1st of month
                        FirstPayrollStartFrom = DateTime.UtcNow, // or item.FirstPayrollStartFrom
                        PayFrequency = "Monthly", // or derive from item
                        CompanyId = companyId,
                        
                    });

                    paySchedule = await _payScheduleRepo.GetByIdAsync(payId);
                    summary.CreatedPaySchedules.Add(item.PayScheduleName);
                }

                // Create Employee
                var employee = new Employee
                {
                    EmployeeCode = item.EmployeeCode,
                    FullName = item.FullName,
                    DateOfJoining = item.DateOfJoining,
                    WorkEmail = item.WorkEmail,
                    MobileNumber = item.MobileNumber,
                    IsDirector = item.IsDirector,
                    Gender = item.Gender,
                    DepartmentId = dept!.Id,
                    DesignationId = desig!.Id,
                    WorkLocationId = location!.Id,
                    PayScheduleId = item.PayScheduleId,
                    PortalAccessEnabled = item.PortalAccessEnabled,
                    CompanyId = companyId // ✅ important
                };

                var id = await _repo.CreateAsync(employee);
                summary.Inserted++;

                if (item.PortalAccessEnabled)
                    await SendSetupEmailAsync(item.WorkEmail, item.FullName, id);
            }

            return summary;
        }


        private async Task SendSetupEmailAsync(string email, string fullName, int employeeId)
        {
            var payload = new SetupPasswordPayload
            {
                EmployeeId = employeeId,
                Email = email,
                Expiry = DateTime.UtcNow.AddDays(7)
            };

            var jsonPayload = JsonSerializer.Serialize(payload);
            var encryptedToken = AesEncryptionHelper.EncryptQueryString(jsonPayload);
            var encodedToken = Uri.EscapeDataString(encryptedToken);
            var setupLink = $"https://digipay.digicodesoftware.com/setup-password?token={encodedToken}";

            Console.WriteLine($"[TOKEN DEBUG] Encrypted setup token for {email}: {encryptedToken}");
            await _emailService.SendEmailAsync(
                         email,
                         "Welcome to DigiPay - Set Your Password",
                         $@"
        <p>Hi {fullName},</p>
        <p>Welcome aboard! You can now access your employee portal where you can:</p>
        <ul>
            <li>View payslips</li>
            <li>Submit IT declarations</li>
            <li>Create reimbursement claims</li>
        </ul>
        <p><a href='{setupLink}'>Click here to set your password</a></p>
        <p>This link will expire in 24 hours for security reasons.</p>
        <p>Cheers,<br/>HIT System Team</p>"
                     );
        }

        public async Task<byte[]> ExportEmployeesAsync()
        {
            int companyId = GetCurrentCompanyId();
            var employees = await _repo.GetAllByCompanyIdAsync(companyId);
            var company = await _companyRepo.GetCompanyByIdAsync(companyId);

            var exportList = new List<EmployeeExportDto>();
            foreach (var e in employees)
            {
                var dept = await _deptRepo.GetByIdAsync(e.DepartmentId, companyId);
                var desig = await _designationRepo.GetByIdAsync(e.DesignationId);
                var loc = await _locationRepo.GetByIdAsync(e.WorkLocationId);
                var pay = await _payScheduleRepo.GetByIdAsync(e.PayScheduleId);

                exportList.Add(new EmployeeExportDto
                {
                    EmployeeCode = e.EmployeeCode,
                    FullName = e.FullName,
                    DateOfJoining = e.DateOfJoining,
                    WorkEmail = e.WorkEmail,
                    MobileNumber = e.MobileNumber,
                    IsDirector = e.IsDirector,
                    Gender = e.Gender,
                    DepartmentName = dept?.Name ?? "N/A",
                    DesignationTitle = desig?.Title ?? "N/A",
                    WorkLocationName = loc?.Name ?? "N/A",
                    CompanyName = company?.CompanyName ?? "N/A",
                    PayScheduleName = pay?.Name ?? "N/A",
                    PortalAccessEnabled = e.PortalAccessEnabled
                });
            }

            return ExcelHelper.ExportToExcel(exportList, "Employees");
        }

        public async Task<EmployeeImportSummary> ImportEmployeesAsync(Stream fileStream)
        {
            var importList = ExcelHelper.ImportFromExcel<EmployeeImportRequest>(fileStream);
            return await ImportAsync(importList);
        }

        private Employee MapToModel(EmployeeRequest req, int companyId) => new()
        {
            EmployeeCode = req.EmployeeCode,
            FullName = req.FullName,
            DateOfJoining = req.DateOfJoining,
            WorkEmail = req.WorkEmail,
            MobileNumber = req.MobileNumber,
            IsDirector = req.IsDirector,
            Gender = req.Gender,
            DepartmentId = req.DepartmentId,
            DesignationId = req.DesignationId,
            WorkLocationId = req.WorkLocationId,
            PayScheduleId = req.PayScheduleId,
            CompanyId = companyId, // ✅ token value
            PortalAccessEnabled = req.PortalAccessEnabled
        };

        private EmployeeResponse MapToResponse(Employee model) => new()
        {
            Id = model.Id,
            EmployeeCode = model.EmployeeCode,
            FullName = model.FullName,
            DateOfJoining = model.DateOfJoining,
            WorkEmail = model.WorkEmail,
            MobileNumber = model.MobileNumber,
            IsDirector = model.IsDirector,
            Gender = model.Gender,
            DepartmentId = model.DepartmentId,
            DesignationId = model.DesignationId,
            WorkLocationId = model.WorkLocationId,
            PayScheduleId = model.PayScheduleId,
            CompanyId = model.CompanyId,
            PortalAccessEnabled = model.PortalAccessEnabled
        };
         
        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);

            Console.WriteLine("Claims in HttpContext:");
            var claims = _httpContextAccessor.HttpContext?.User?.Claims;
            if (claims != null)
            {
                foreach (var c in claims)
                    Console.WriteLine($"{c.Type} = {c.Value}");
            }

            if (!companyId.HasValue)
            {
                Console.WriteLine("⚠️ CompanyId claim missing or invalid!");
                throw new UnauthorizedAccessException("Company context missing");
            }

            return companyId.Value;
        }
    }
}
