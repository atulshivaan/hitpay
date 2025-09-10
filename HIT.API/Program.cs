using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using HIT.API.Middleware;
using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.AdvancePay;
using HIT.BLL.Interfaces.ApprovalEngine;
using HIT.BLL.Interfaces.ApprovalMaster;
using HIT.BLL.Interfaces.Attendance;
using HIT.BLL.Interfaces.BankDetailss;
using HIT.BLL.Interfaces.Company;
using HIT.BLL.Interfaces.Employee;
using HIT.BLL.Interfaces.EmployeeLeave;
using HIT.BLL.Interfaces.EmployeeSalarySlip;
using HIT.BLL.Interfaces.ModuleMaster;
using HIT.BLL.Interfaces.Policy;
using HIT.BLL.Interfaces.Policy.AttendancePolicy;
using HIT.BLL.Interfaces.Policy.Compliance;
using HIT.BLL.Interfaces.Policy.Late_Policy;
using HIT.BLL.Interfaces.Policy.Work_Type;
using HIT.BLL.Interfaces.RoleListMaster;
using HIT.BLL.Interfaces.Salary;
using HIT.BLL.Interfaces.StatusMaster;
using HIT.BLL.Services;
using HIT.BLL.Services.AdvancePay;
using HIT.BLL.Services.ApprovalEngine;
using HIT.BLL.Services.ApprovalMaster;
using HIT.BLL.Services.Attendance;
using HIT.BLL.Services.BankDetailss;
using HIT.BLL.Services.Company;
using HIT.BLL.Services.EmployeeLeave;
using HIT.BLL.Services.EmployeeSalarySlip;
using HIT.BLL.Services.ModuleMaster;
using HIT.BLL.Services.Policy;
using HIT.BLL.Services.Policy.AttendancePolicy;
using HIT.BLL.Services.Policy.Compliance;
using HIT.BLL.Services.Policy.LatePolicy;
using HIT.BLL.Services.Policy.Work_Type;
using HIT.BLL.Services.RoleListMaster;
using HIT.BLL.Services.Salary;
using HIT.BLL.Services.StatusMaster;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.Common.Models;
using HIT.DAL.db;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.AdvancePay;
using HIT.DAL.Interfaces.ApplyLeave;
using HIT.DAL.Interfaces.ApprovalEngine;
using HIT.DAL.Interfaces.Attendance;
using HIT.DAL.Interfaces.BankDetailss;
using HIT.DAL.Interfaces.Company;
using HIT.DAL.Interfaces.EmployeeAdditional;
using HIT.DAL.Interfaces.EmployeeSalarySlip;
using HIT.DAL.Interfaces.ModuleMaster;
using HIT.DAL.Interfaces.Policy;
using HIT.DAL.Interfaces.Policy.AttendancePolicy;
using HIT.DAL.Interfaces.Policy.Compliance;
using HIT.DAL.Interfaces.Policy.LatePolicy;
using HIT.DAL.Interfaces.Policy.Work_Type;
using HIT.DAL.Interfaces.RoleListMaster;
using HIT.DAL.Interfaces.Salary;
using HIT.DAL.Interfaces.StatusMaster;
using HIT.DAL.Models;
using HIT.DAL.Repositories;
using HIT.DAL.Repositories.AdvancePay;
using HIT.DAL.Repositories.ApplyLeave;
using HIT.DAL.Repositories.ApprovalEngine;
using HIT.DAL.Repositories.Attendance;
using HIT.DAL.Repositories.BankDetailss;
using HIT.DAL.Repositories.Company;
using HIT.DAL.Repositories.EmployeeAdditional;
using HIT.DAL.Repositories.EmployeeSalarySlip;
using HIT.DAL.Repositories.ModuleMaster;
using HIT.DAL.Repositories.Policy;
using HIT.DAL.Repositories.Policy.AttendancePolicy;
using HIT.DAL.Repositories.Policy.Compliance;
using HIT.DAL.Repositories.Policy.LatePolicy;
using HIT.DAL.Repositories.Policy.Work_Type;
using HIT.DAL.Repositories.RoleListMaster;
using HIT.DAL.Repositories.Salary;
using HIT.DAL.Repositories.StatusMaster;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Prometheus;
using System.Data;
using System.Data.SqlClient;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ✅ Debug: Print connection string to verify database name
var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
Console.WriteLine("🧠 Using DB Connection: " + connStr);

// ✅ 1. EF Core DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connStr));
// Initialize the connection helper
DbContextHelper.Initialize(builder.Configuration);

// ✅ 2. Config Bindings
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

// ✅ 3. Repositories & Services
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IOTPRepository, OTPRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenHelper, TokenHelper>();
builder.Services.AddScoped<IEmailService, EmailHelper>();
builder.Services.AddScoped<ISmsService, TwilioSmsService>();
builder.Services.AddScoped<ICloudinaryService, CloudinaryService>();



builder.Services.AddScoped<IPermissionRepository, PermissionRepository>();
builder.Services.AddScoped<IPermissionService, PermissionService>();

builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();


builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();

builder.Services.AddScoped<IPayScheduleRepository, PayScheduleRepository>();
builder.Services.AddScoped<IPayScheduleService, PayScheduleService>();
builder.Services.AddScoped<IRepository<PaySchedule>, PayScheduleRepository>();
builder.Services.AddScoped<IPayScheduleImportExportService, PayScheduleImportExportService>();
builder.Services.AddScoped<IImportExportService<PaySchedule>, ImportExportService<PaySchedule>>();
builder.Services.AddScoped<IDesignationRepository, DesignationRepository>();
builder.Services.AddScoped<IDesignationService, DesignationService>();
builder.Services.AddScoped<IWorkLocationRepository, WorkLocationRepository>();
builder.Services.AddScoped<IWorkLocationService, WorkLocationService>();

builder.Services.AddScoped<IShiftRepository, ShiftRepository>();
builder.Services.AddScoped<IShiftService, ShiftService>();
builder.Services.AddScoped<ITokenManager, TokenManager>();

builder.Services.AddScoped<IOrgComponentConfigService, OrgComponentConfigService>();
builder.Services.AddScoped<IOrgComponentConfigRepository, OrgComponentConfigRepository>();
builder.Services.AddScoped<IAttendanceService, AttendanceService>();
builder.Services.AddScoped<IAttendanceRepository, AttendanceRepository>();

builder.Services.AddScoped<ISalaryService, SalaryService>();
builder.Services.AddScoped<ISalaryRepository, SalaryRepository>();


builder.Services.AddScoped<IPersonalDetailsService, PersonalDetailsService>();
builder.Services.AddScoped<IPersonalDetailsRepository, PersonalDetailsRepository>();

// Weekend Policy Master
builder.Services.AddScoped<IWeekendPolicyMasterRepository, WeekendPolicyMasterRepository>();
builder.Services.AddScoped<IWeekendPolicyService, WeekendPolicyService>();

// Weekend Policy Mapping
builder.Services.AddScoped<IWeekendPolicyMappingRepository, WeekendPolicyMappingRepository>();
builder.Services.AddScoped<IWeekendPolicyMappingService, WeekendPolicyMappingService>();

builder.Services.AddScoped<IHolidayListService, HolidayListService>();
builder.Services.AddScoped<IHolidayListRepository, HolidayListRepository>();


builder.Services.AddScoped<ILeaveTypeRepository, LeaveTypeRepository>();
builder.Services.AddScoped<ILeaveTypeService, LeaveTypeService>();

builder.Services.AddScoped<IComplianceService, ComplianceService>();
builder.Services.AddScoped<IComplianceRepository, ComplianceRepository>();

builder.Services.AddScoped<IComplianceRuleDetailService, ComplianceRuleDetailService>();
builder.Services.AddScoped<IComplianceRuleDetailRepository, ComplianceRuleDetailRepository>();


builder.Services.AddScoped<IOTRateSlabMasterService, OTRateSlabMasterService>();
builder.Services.AddScoped<IOTRateSlabMasterRepository, OTRateSlabMasterRepository>();

builder.Services.AddScoped<IOTRateSlabAssignmentRuleRepository , OTRateSlabAssignmentRuleRepository>();
builder.Services.AddScoped<IOTRateSlabAssignmentRuleService, OTRateSlabAssignmentRuleService>();

builder.Services.AddScoped<IPaymentAdjustmentService, PaymentAdjustmentService>();
builder.Services.AddScoped<IPaymentAdjustmentRepository, PaymentAdjustmentRepository>();

builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICategoryMasterRepository, CategoryRepository>();

builder.Services.AddScoped<IEmploymentTypeMasterService, EmploymentTypeMasterService>();
builder.Services.AddScoped<IEmploymentTypeMasterRepository, EmploymentTypeMasterRepository>();

builder.Services.AddScoped<IWorkNatureMasterService, WorkNatureMasterService>();
builder.Services.AddScoped<IWorkNatureMasterRepository, WorkNatureMasterRepository>();

builder.Services.AddScoped<IWorkTypeMasterService, WorkTypeMasterService>();
builder.Services.AddScoped<IWorkTypeMasterRepository, WorkTypeMasterRepository>();

builder.Services.AddScoped<ILatePolicyRepository, LatePolicyRepository>();
builder.Services.AddScoped<ILatePolicyService, LatePolicyService>();

builder.Services.AddScoped<IAttendancePolicyRepository, AttendancePolicyRepository>();
builder.Services.AddScoped<IAttendancePolicyService, AttendancePolicyService>();


builder.Services.AddScoped<IEmployeeSalarySlipRepository, EmployeeSalarySlipRepository>();
builder.Services.AddScoped<IEmployeeSalarySlipservice,EmployeeSalarySlipservice>();


builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<ICompanyRepository,CompanyRepository>();

builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();

builder.Services.AddScoped<IEmployeeRoleMappingService, EmployeeRoleMappingService>();
builder.Services.AddScoped<IEmployeeRoleMappingRepository, EmployeeRoleMappingRepository>();
builder.Services.AddScoped<IEmployeeLeaveRepository, EmployeeLeaveRepository>();
builder.Services.AddScoped<IEmployeeLeaveService, EmployeeLeaveService>();


builder.Services.AddScoped<IUserRoleMappingRepository, UserRoleMappingRepository>();
builder.Services.AddScoped<IUserRoleMappingService, UserRoleMappingService>();

builder.Services.AddScoped<IStatusMasterService, StatusMasterService>();
builder.Services.AddScoped<IStatusMasterRespository, StatusMasterRespository>();

builder.Services.AddScoped<IRequestTypeMasterRepository, RequestTypeMasterRepository>();
builder.Services.AddScoped<IRequestTypeMasterService, RequestTypeMasterService>();

builder.Services.AddScoped<IGenericRequestRepository, GenericRequestRepository>();
builder.Services.AddScoped<IGenericRequestService, GenericRequestService>();

builder.Services.AddScoped<IApprovalMasterRepository, ApprovalMasterRepository>();
builder.Services.AddScoped<IApprovalMasterService, ApprovalMasterService>();

builder.Services.AddScoped<IApprovalRuleRoleRespository, ApprovalRuleRoleRepository>();
builder.Services.AddScoped<IApprovalRuleRoleService, ApprovalRuleRoleService>();

builder.Services.AddScoped<IApprovalRuleService, ApprovalRuleService>();
builder.Services.AddScoped<IApprovalRuleRepository, ApprovalRuleRepository>();


builder.Services.AddScoped< IBankDetailService, BankDetailService > ();
builder.Services.AddScoped<IBankDetailsRepository, BankDetailsRepository>();
builder.Services.AddScoped<IModuleRepository, ModuleRepository>();
builder.Services.AddScoped<IModuleService, ModuleService>();

builder.Services.AddScoped<IAdvancePaymenService, AdvancePaymentService>();
builder.Services.AddScoped<IAdvancePaymentRepository, AdvancePaymentRepository>();


builder.Services.AddHttpClient<GeoLocationService>();
builder.Services.AddHttpContextAccessor();



// ✅ 4. Dapper connection
builder.Services.AddScoped<IDbConnection>(sp =>
    new SqlConnection(connStr));

// ✅ 5. JWT Config
var jwtKey = builder.Configuration["Jwt:Key"];
var key = Encoding.UTF8.GetBytes(jwtKey!);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(key),
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.NameIdentifier
        };

        // Map CompanyId from JWT to HttpContext.User
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = ctx =>
            {
                var companyIdClaim = ctx.Principal?.Claims.FirstOrDefault(
                    c => c.Type == "CompanyId" || c.Type.EndsWith("/CompanyId")
                );
                if (companyIdClaim != null)
                {
                    var claimsIdentity = (ClaimsIdentity)ctx.Principal.Identity!;
                    // Avoid duplicate claim
                    if (!claimsIdentity.HasClaim(c => c.Type == "CompanyId"))
                        claimsIdentity.AddClaim(new Claim("CompanyId", companyIdClaim.Value));
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

// ✅ 6. Middleware: CORS, JSON, Cache
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

builder.Services.AddMemoryCache();

var encryptionKey = builder.Configuration["Encryption:AesKey"];
AesEncryptionHelper.Initialize(encryptionKey);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });
// ✅ 7. Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "HIT API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Enter 'Bearer' followed by your token.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Id = "Bearer",
                    Type = ReferenceType.SecurityScheme
                }
            },
            Array.Empty<string>()
        }
    });
});
builder.Services.AddHttpContextAccessor();
var app = builder.Build();
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

// ✅ 8. DB Ensure (ONLY create if doesn't exist — no delete!)
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    
  
    

    app.UseSwagger();
    app.UseSwaggerUI();
}
// ✅ Swagger now outside the 'Development' check — available in all envs
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "HIT API v1");
    c.RoutePrefix = "docs"; // 👉 Swagger will be at /docs instead of /
});


// ✅ 9. Middleware Pipeline
app.UseCors("AllowAll");
app.UseMiddleware<ErrorHandlerMiddleware>();
app.UseHttpMetrics();
app.UseRouting();
app.UseAuthentication();
app.UseMiddleware<RateLimitMiddleware>();
app.UseAuthorization();

app.MapMetrics();
app.MapControllers();

app.Run();
