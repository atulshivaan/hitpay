using HIT.BLL.Interfaces;
using HIT.Common.DTOs.Employee;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using HIT.DAL.Models.Employee;
using System.Text.Json;

namespace HIT.BLL.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repo;
        private readonly IEmployeeLoginRepository _loginRepo;
        private readonly IEmailService _emailService;
        private readonly IDepartmentRepository _deptRepo;
        private readonly IDesignationRepository _designationRepo;
        private readonly IWorkLocationRepository _locationRepo;

        public EmployeeService(
            IEmployeeRepository repo,
            IEmployeeLoginRepository loginRepo,
            IEmailService emailService,
            IDepartmentRepository deptRepo,
            IDesignationRepository designationRepo,
            IWorkLocationRepository locationRepo)
        {
            _repo = repo;
            _loginRepo = loginRepo;
            _emailService = emailService;
            _deptRepo = deptRepo;
            _designationRepo = designationRepo;
            _locationRepo = locationRepo;
        }

        public async Task<int> CreateAsync(EmployeeRequest request)
        {
            var model = MapToModel(request);
            int employeeId = await _repo.CreateAsync(model);

            if (request.PortalAccessEnabled)
                await SendSetupEmailAsync(request.WorkEmail, request.FullName, employeeId);

            return employeeId;
        }

        public async Task<bool> UpdateAsync(int id, EmployeeRequest request)
        {
            var model = MapToModel(request);
            model.Id = id;
            return await _repo.UpdateAsync(model);
        }

        public async Task<EmployeeResponse?> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            return data == null ? null : MapToResponse(data);
        }

        public async Task<List<EmployeeResponse>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(MapToResponse).ToList();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }

        public async Task<EmployeeImportSummary> ImportAsync(List<EmployeeImportRequest> list)
        {
            var summary = new EmployeeImportSummary { TotalProcessed = list.Count };

            foreach (var item in list)
            {
                var existing = await _repo.GetAllAsync();
                if (existing.Any(e =>
                    e.WorkEmail.Equals(item.WorkEmail, StringComparison.OrdinalIgnoreCase) ||
                    e.EmployeeCode.Equals(item.EmployeeCode, StringComparison.OrdinalIgnoreCase)))
                {
                    summary.SkippedDuplicates.Add(item.WorkEmail);
                    continue;
                }

                var dept = await _deptRepo.GetByNameAsync(item.DepartmentName);
                if (dept == null)
                {
                    int deptId = await _deptRepo.CreateAsync(new Department { Name = item.DepartmentName });
                    dept = await _deptRepo.GetByIdAsync(deptId);
                    summary.CreatedDepartments.Add(item.DepartmentName);
                }

                var desig = await _designationRepo.GetByTitleAsync(item.DesignationTitle);
                if (desig == null)
                {
                    int desigId = await _designationRepo.CreateAsync(new Designation { Title = item.DesignationTitle });
                    desig = await _designationRepo.GetByIdAsync(desigId);
                    summary.CreatedDesignations.Add(item.DesignationTitle);
                }

                var location = await _locationRepo.GetByNameAsync(item.WorkLocationName);
                if (location == null)
                {
                    int locId = await _locationRepo.CreateAsync(new WorkLocation
                    {
                        Name = item.WorkLocationName,
                        AddressLine1 = "NA",
                        City = "NA",
                        State = "NA",
                        PinCode = "000000"
                    });
                    location = await _locationRepo.GetByIdAsync(locId);
                    summary.CreatedWorkLocations.Add(item.WorkLocationName);
                }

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
                    PortalAccessEnabled = item.PortalAccessEnabled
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
                Expiry = DateTime.UtcNow.AddDays(1)
            };

            var jsonPayload = JsonSerializer.Serialize(payload);
            var encryptedToken = AesEncryptionHelper.EncryptQueryString(jsonPayload);
            var setupLink = $"https://yourdomain.com/setup-password?token={encryptedToken}";

            // ✅ Print token to console for testing
            Console.WriteLine($"[TOKEN DEBUG] Encrypted setup token for {email}: {encryptedToken}");

            await _emailService.SendEmailAsync(
                email,
                "Welcome to HIT System - Set Your Password",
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

        private Employee MapToModel(EmployeeRequest req) => new()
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
            PortalAccessEnabled = model.PortalAccessEnabled
        };
    }
}
