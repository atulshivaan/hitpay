using HIT.API.Middleware;
using HIT.BLL.Interfaces;
using HIT.BLL.Services;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.Common.Models;
using HIT.DAL.db;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using HIT.DAL.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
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

builder.Services.AddScoped<IEmployeeLoginRepository, EmployeeLoginRepository>();
builder.Services.AddScoped<IEmployeeAuthService, EmployeeAuthService>();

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
            RoleClaimType = ClaimTypes.Role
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

builder.Services.AddControllers().AddJsonOptions(options =>
{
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

var app = builder.Build();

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
