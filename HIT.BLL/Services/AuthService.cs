using BCrypt.Net;
using DocumentFormat.OpenXml.Spreadsheet;
using HIT.BLL.Interfaces;
using HIT.Common.DTOs;
using HIT.Common.DTOs.Auth;
using HIT.Common.DTOs.Employee;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.ModuleMaster;
using HIT.DAL.Models;
using HIT.DAL.Models.EmployeeEntity;
using HIT.DAL.Repositories;
using Microsoft.AspNetCore.Http;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using Twilio.Jwt.AccessToken;

namespace HIT.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IOTPRepository _otpRepo;
        private readonly ITokenHelper _tokenHelper;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly ITokenManager _tokenManager;
        private readonly GeoLocationService _geoService;
        private readonly IHttpContextAccessor _httpContext;
        private readonly IModuleRepository _moduleRepo;
        private readonly IPermissionRepository _permissionRepo;

        private const string PhonePattern = @"^[6-9]\d{9}$";
        private const string PhoneWithCountryCodePattern = @"^\+91[6-9]\d{9}$";
        private const string EmailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        public AuthService(
            IUserRepository userRepo,
            IOTPRepository otpRepo,
            ITokenHelper tokenHelper,
            IEmailService emailService,
            ISmsService smsService,
            ICloudinaryService cloudinaryService,
            GeoLocationService geoService,
            IHttpContextAccessor httpContext,
             IModuleRepository moduleRepo,           
    IPermissionRepository permissionRepo ,   


            ITokenManager tokenManager)
        {
            _userRepo = userRepo;
            _otpRepo = otpRepo;
            _tokenHelper = tokenHelper;
            _emailService = emailService;
            _smsService = smsService;
            _cloudinaryService = cloudinaryService;
            _tokenManager = tokenManager;
            _geoService = geoService;
            _httpContext = httpContext;
            _moduleRepo = moduleRepo;               
            _permissionRepo = permissionRepo;     

        }

        public async Task<SignupResponse> SignupAsync(SignupRequest request)
        {
            request.EmailOrPhone = NormalizePhone(request.EmailOrPhone);

            var existingUser = await _userRepo.GetByEmailOrPhoneAsync(request.EmailOrPhone);
            if (existingUser != null)
                throw new Exception("User already exists.");

            var isEmail = Regex.IsMatch(request.EmailOrPhone, EmailPattern);
            var isPhone = Regex.IsMatch(request.EmailOrPhone, PhoneWithCountryCodePattern);

            if (!isEmail && !isPhone)
                throw new Exception("Invalid email or phone number format.");

            if (!Regex.IsMatch(request.Password, @"^(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$"))
                throw new Exception("Password must be at least 6 characters, contain one uppercase letter, one number, and one special character.");

            var hash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var newUser = new User
            {
                Name = request.Name,
                EmailOrPhone = request.EmailOrPhone,
                PasswordHash = hash,
                Role = request.Role.ToString(),
                IsVerified = false,
                CreatedAt = DateTime.UtcNow
            };

            var createdUser = await _userRepo.CreateUserAsync(newUser);
          
            await _userRepo.SaveTrialAsync(new UserTrial
            {
                UserId = createdUser.UserId,
                TrialStart = DateTime.UtcNow,
                TrialEnd = DateTime.UtcNow.AddDays(7)
            });

            var otp = new Random().Next(1000, 9999).ToString();
            await _otpRepo.SaveOtpAsync(request.EmailOrPhone, otp);

            if (isPhone)
                await _smsService.SendSmsAsync(request.EmailOrPhone);
            else
                await _emailService.SendEmailAsync(
                    request.EmailOrPhone,
                    "Your OTP Code",
                    $"<p>📨 Your OTP is: <strong>{otp}</strong></p>"
                );

            return new SignupResponse
            {
                User = new UserDTO
                {
                    UserId = createdUser.UserId,
                    Name = createdUser.Name,
                    EmailOrPhone = createdUser.EmailOrPhone,
                    Role = createdUser.Role,
                    IsVerified = false,
                    CreatedAt = createdUser.CreatedAt
                },
                Message = $"OTP sent to {request.EmailOrPhone}. Please verify."
            };
        }

        public async Task<BaseResponse> ForgotPasswordAsync(ForgotPasswordRequest request)
        {
            request.EmailOrPhone = NormalizePhone(request.EmailOrPhone);

            var user = await _userRepo.GetByEmailOrPhoneAsync(request.EmailOrPhone)
                ?? throw new Exception("User not found.");

            var otp = new Random().Next(1000, 9999).ToString();
            await _otpRepo.SaveOtpAsync(request.EmailOrPhone, otp);

            if (Regex.IsMatch(request.EmailOrPhone, PhoneWithCountryCodePattern))
                await _smsService.SendSmsAsync(request.EmailOrPhone);
            else
                await _emailService.SendEmailAsync(
                    request.EmailOrPhone,
                    "Reset Password OTP",
                    $"<p>🔐 Your password reset OTP is: <strong>{otp}</strong></p>"
                );

            return new BaseResponse { Message = "OTP sent for password reset." };
        }

        public async Task<AuthResponse> VerifyOtpAsync(OtpVerifyRequest request)
        {
            request.EmailOrPhone = NormalizePhone(request.EmailOrPhone);
            var isPhone = Regex.IsMatch(request.EmailOrPhone, PhoneWithCountryCodePattern);

            bool isValid = isPhone
                ? await _smsService.VerifyOtpAsync(request.EmailOrPhone, request.Otp)
                : await _otpRepo.ValidateOtpAsync(request.EmailOrPhone, request.Otp);

            if (!isValid)
                throw new Exception("Invalid or expired OTP.");

            if (!isPhone)
                await _otpRepo.MarkOtpUsedAsync(request.EmailOrPhone, request.Otp);

            var user = await _userRepo.GetByEmailOrPhoneAsync(request.EmailOrPhone)
                ?? throw new Exception("User not found.");

            if (user.IsVerified)
                return new AuthResponse
                {
                    User = new UserDTO
                    {
                        UserId = user.UserId,
                        Name = user.Name,
                        EmailOrPhone = user.EmailOrPhone,
                        Role = user.Role,
                        IsVerified = true,
                        CreatedAt = user.CreatedAt
                    },
                    Message = "User already verified."
                };

            user.IsVerified = true;
            await _userRepo.UpdateUserAsync(user);
            await GrantAllPermissionsForUserAsync(user.UserId, user.CompanyId ?? 0);

            var token = _tokenHelper.GenerateJwt(user);
            var refreshToken = await _tokenManager.GenerateAndSaveRefreshToken(user.UserId);
           

            return new AuthResponse
            {
                User = new UserDTO
                {
                    UserId = user.UserId,
                    Name = user.Name,
                    EmailOrPhone = user.EmailOrPhone,
                    Role = user.Role,
                    IsVerified = true,
                    CreatedAt = user.CreatedAt
                },
                Token = token,
                RefreshToken = refreshToken.Token,
                Message = "OTP verified and user activated.",
               
            };
        }

        public async Task<BaseResponseWithResetToken> VerifyResetOtpAndGetTokenAsync(OtpVerifyRequest request)
        {
            request.EmailOrPhone = NormalizePhone(request.EmailOrPhone);
            var isPhone = Regex.IsMatch(request.EmailOrPhone, PhoneWithCountryCodePattern);

            bool isValid = isPhone
                ? await _smsService.VerifyOtpAsync(request.EmailOrPhone, request.Otp)
                : await _otpRepo.ValidateOtpAsync(request.EmailOrPhone, request.Otp);

            if (!isValid)
                throw new Exception("Invalid or expired OTP.");

            if (!isPhone)
                await _otpRepo.MarkOtpUsedAsync(request.EmailOrPhone, request.Otp);

            var user = await _userRepo.GetByEmailOrPhoneAsync(request.EmailOrPhone)
                ?? throw new Exception("User not found.");

            var rawToken = Guid.NewGuid().ToString();
            var token = new PasswordResetToken
            {
                UserId = user.UserId,
                Token = rawToken,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(10)
            };

            await _userRepo.SavePasswordResetTokenAsync(token);

            return new BaseResponseWithResetToken
            {
                Message = "OTP verified. Use resetToken to reset your password.",
                ResetToken = rawToken
            };
        }

        public async Task<BaseResponse> ResetPasswordWithTokenAsync(ResetWithTokenRequest request)
        {
            var tokenEntity = await _userRepo.GetValidPasswordResetTokenAsync(request.ResetToken)
                ?? throw new Exception("Invalid or expired reset token.");

            var hash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            await _userRepo.UpdatePasswordAsync(tokenEntity.User.EmailOrPhone, hash);
            await _userRepo.MarkPasswordResetTokenAsUsedAsync(tokenEntity.Id);

            return new BaseResponse { Message = "Password reset successful." };
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            request.EmailOrPhone = NormalizePhone(request.EmailOrPhone);

            var user = await _userRepo.GetByEmailOrPhoneAsync(request.EmailOrPhone)
                ?? throw new Exception("User not found.");
            if (!user.IsVerified)
                throw new Exception("Account not verified.");

            var validPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
            if (!validPassword)
                throw new Exception("Invalid password.");

            var token = _tokenHelper.GenerateJwt(user);
            var refreshToken = await _tokenManager.GenerateAndSaveRefreshToken(user.UserId);
            var trial = await _userRepo.GetTrialByUserIdAsync(user.UserId);
            if (trial != null && DateTime.UtcNow > trial.TrialEnd)
                throw new Exception("Your free trial has expired. Please contact support to continue.");

            return new AuthResponse
            {
                User = new UserDTO
                {
                    UserId = user.UserId,
                    Name = user.Name,
                    EmailOrPhone = user.EmailOrPhone,
                    Role = user.Role,
                    IsVerified = true,
                    CreatedAt = user.CreatedAt
                },
                Token = token,
                RefreshToken = refreshToken.Token,
                Message = "Login successful."
            };
        }

        public async Task<BaseResponse> SendOtpForLoginAsync(string emailOrPhone)
        {
            emailOrPhone = NormalizePhone(emailOrPhone);

            var user = await _userRepo.GetByEmailOrPhoneAsync(emailOrPhone)
                ?? throw new Exception("User not found.");
            if (!user.IsVerified)
                throw new Exception("User is not verified.");

            var otp = new Random().Next(1000, 9999).ToString();
            await _otpRepo.SaveOtpAsync(emailOrPhone, otp);

            if (Regex.IsMatch(emailOrPhone, PhoneWithCountryCodePattern))
                await _smsService.SendSmsAsync(emailOrPhone);
            else
                await _emailService.SendEmailAsync(
                    emailOrPhone,
                    "Login OTP",
                    $"<p>🔑 Your login OTP is: <strong>{otp}</strong></p>"
                );

            return new BaseResponse { Message = "OTP sent for login." };
        }

        public async Task<AuthResponse> LoginWithOtpAsync(OtpLoginRequest request)
        {
            request.EmailOrPhone = NormalizePhone(request.EmailOrPhone);

            bool isPhone = Regex.IsMatch(request.EmailOrPhone, PhoneWithCountryCodePattern);
            bool otpIsValid = isPhone
                ? await _smsService.VerifyOtpAsync(request.EmailOrPhone, request.Otp)
                : await _otpRepo.ValidateOtpAsync(request.EmailOrPhone, request.Otp);

            if (!otpIsValid)
                throw new Exception("Invalid or expired OTP.");

            if (!isPhone)
                await _otpRepo.MarkOtpUsedAsync(request.EmailOrPhone, request.Otp);

            var user = await _userRepo.GetByEmailOrPhoneAsync(request.EmailOrPhone)
                ?? throw new Exception("User not found.");

            var token = _tokenHelper.GenerateJwt(user);
            var refreshToken = await _tokenManager.GenerateAndSaveRefreshToken(user.UserId);

            return new AuthResponse
            {
                User = new UserDTO
                {
                    UserId = user.UserId,
                    Name = user.Name,
                    EmailOrPhone = user.EmailOrPhone,
                    Role = user.Role,
                    IsVerified = user.IsVerified,
                    CreatedAt = user.CreatedAt
                },
                Token = token,
                RefreshToken = refreshToken.Token,
                Message = "Login via OTP successful."
            };
        }

        public async Task<AuthResponse> RefreshAccessTokenAsync(string oldRefreshToken)
        {
            var allTokens = await _userRepo.GetAllActiveRefreshTokensAsync();
            var tokenEntity = allTokens.FirstOrDefault(t =>
                !t.IsRevoked &&
                t.ExpiresAt > DateTime.UtcNow &&
                BCrypt.Net.BCrypt.Verify(oldRefreshToken, t.Token)
            );

            if (tokenEntity == null)
                throw new Exception("Invalid or expired refresh token.");

            var user = tokenEntity.User ?? throw new Exception("User not found.");

            tokenEntity.IsRevoked = true;
            await _userRepo.RevokeRefreshTokenAsync(tokenEntity);

            var refreshToken = await _tokenManager.GenerateAndSaveRefreshToken(user.UserId);
            var newAccessToken = _tokenHelper.GenerateJwt(user);

            return new AuthResponse
            {
                User = new UserDTO
                {
                    UserId = user.UserId,
                    Name = user.Name,
                    EmailOrPhone = user.EmailOrPhone,
                    Role = user.Role,
                    IsVerified = user.IsVerified,
                    CreatedAt = user.CreatedAt

                },
                Token = newAccessToken,
                RefreshToken = refreshToken.Token,
                Message = "Access token refreshed successfully with new refresh token."
            };
        }

        public async Task<BaseResponse> LogoutAsync(string refreshToken)
        {
            var allTokens = await _userRepo.GetAllActiveRefreshTokensAsync();
            var tokenEntity = allTokens.FirstOrDefault(t =>
                !t.IsRevoked &&
                t.ExpiresAt > DateTime.UtcNow &&
                BCrypt.Net.BCrypt.Verify(refreshToken, t.Token)
            );

            if (tokenEntity == null)
                throw new Exception("Invalid or expired refresh token.");

            if (tokenEntity.IsRevoked)
                return new BaseResponse { Message = "Token already revoked." };

            await _userRepo.RevokeRefreshTokenAsync(tokenEntity);
            return new BaseResponse { Message = "Logout successful." };
        }

        public async Task<BaseResponse> UpdateProfileAsync(UpdateProfileRequest request)
        {
            var user = await _userRepo.GetByIdAsync(request.UserId)
                ?? throw new Exception("User not found.");

            user.Name = request.Name;

            if (request.ImageStream != null && !string.IsNullOrEmpty(request.FileName))
            {
                string imageUrl = await _cloudinaryService.UploadImageAsync(request.ImageStream, request.FileName);
                user.ImageUrl = imageUrl;
            }

            await _userRepo.UpdateUserAsync(user);
            return new BaseResponse { Message = "Profile updated successfully." };
        }

        private async Task<RefreshToken> GenerateAndSaveRefreshToken(int userId)
        {
            var rawToken = Guid.NewGuid().ToString();
            var hashedToken = BCrypt.Net.BCrypt.HashPassword(rawToken);

            var token = new RefreshToken
            {
                Token = hashedToken,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                UserId = userId
            };

            await _userRepo.SaveRefreshTokenAsync(token);
            return new RefreshToken { Token = rawToken };
        }

        private string NormalizePhone(string input)
        {
            if (Regex.IsMatch(input, PhonePattern))
                return $"+91{input}";
            return input;
        }
        public async Task<BaseResponse> ResendOtpAsync(string emailOrPhone, string? purpose)
        {
            emailOrPhone = NormalizePhone(emailOrPhone);

            var user = await _userRepo.GetByEmailOrPhoneAsync(emailOrPhone)
                ?? throw new Exception("User not found.");

            var otp = new Random().Next(1000, 9999).ToString();
            await _otpRepo.SaveOtpAsync(emailOrPhone, otp);

            if (Regex.IsMatch(emailOrPhone, PhoneWithCountryCodePattern))
            {
                await _smsService.SendSmsAsync(emailOrPhone);
            }
            else
            {
                var subject = $"{(purpose ?? "Verification")} OTP";
                var html = $"<p>🔁 Your OTP is: <strong>{otp}</strong></p>";
                await _emailService.SendEmailAsync(emailOrPhone, subject, html);
            }

            return new BaseResponse { Message = "OTP resent successfully." };
        }

        public async Task<BaseResponse> SetupEmployeePasswordAsync(SetupPasswordRequest request)
        {
            Console.WriteLine("🔹 [Service] SetupEmployeePasswordAsync() STARTED");

            // Step 1: Validate inputs
            if (string.IsNullOrEmpty(request.Token) || string.IsNullOrEmpty(request.NewPassword))
            {
                Console.WriteLine("❌ Missing token or password.");
                throw new Exception("Token and password are required.");
            }

            // Step 2: Decrypt token
            string decryptedJson;
            try
            {
                Console.WriteLine($"🔹 Decrypting token: {request.Token}");
                decryptedJson = AesEncryptionHelper.DecryptQueryString(request.Token);
                Console.WriteLine($"✅ Token decrypted: {decryptedJson}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Token decryption failed: {ex.Message}");
                throw new Exception("Invalid token.");
            }

            // Step 3: Deserialize payload
            SetupPasswordPayload? payload;
            try
            {
                payload = JsonSerializer.Deserialize<SetupPasswordPayload>(decryptedJson);
                if (payload == null)
                    throw new Exception("Payload is null after deserialization.");

                Console.WriteLine($"✅ Payload parsed: EmployeeId={payload.EmployeeId}, Expiry={payload.Expiry}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Payload parsing failed: {ex.Message}");
                throw new Exception("Failed to parse token.");
            }

            // Step 4: Check expiry
            if (payload.Expiry < DateTime.UtcNow)
            {
                Console.WriteLine($"❌ Token expired at {payload.Expiry}, now={DateTime.UtcNow}");
                throw new Exception("Setup link has expired.");
            }

            // Step 5: Hash password
            try
            {
                Console.WriteLine("🔹 Hashing password...");
                var hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

                // Step 6: Save to DB
                Console.WriteLine($"🔹 Saving password for EmployeeId={payload.EmployeeId}...");
                await _userRepo.SavePasswordAsync(payload.EmployeeId, hashedPassword);
                Console.WriteLine("✅ Password saved successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Failed to save password: {ex.Message}");
                throw;
            }

            Console.WriteLine("✅ [Service] SetupEmployeePasswordAsync() COMPLETED");
            return new BaseResponse { Message = "Password set successfully." };
        }
        public async Task<EmployeeLoginResponse?> EmployeeLoginAsync(EmployeeLoginRequest request)
        {
            var employee = await _userRepo.GetByEmailAsync(request.Email);

            if (employee == null)
                return null;

            if (!BCrypt.Net.BCrypt.Verify(request.Password, employee.PasswordHash))
                return null;

            // ✅ get the EmployeeLogin row for this employee
            var employeeLogin = await _userRepo.GetEmployeeLoginByEmployeeIdAsync(employee.EmployeeId);
            if (employeeLogin == null)
            {
                employeeLogin = await _userRepo.CreateEmployeeLoginAsync(new EmployeeLogin
                {
                    EmployeeId = employee.EmployeeId,
                    FullName = employee.FullName,
                    Email = employee.Email,
                    PasswordHash = employee.PasswordHash,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    CompanyId = employee.CompanyId
                });
            }

            // ✅ Grab client IP from HttpContext
            var ipAddress = _httpContext.HttpContext?.Connection?.RemoteIpAddress?.ToString();

            // ✅ Get latitude/longitude using helper
            var (lat, lon) = await _geoService.GetLocationFromIp(ipAddress);

            // ✅ Save login location with EmployeeLoginId
            var loginLocation = new EmployeeLoginLocation
            {
                EmployeeLoginId = employeeLogin.Id,
                Latitude = lat,
                Longitude = lon,
                CreatedAt = DateTime.UtcNow
            };

            await _userRepo.SaveEmployeeLoginLocationAsync(loginLocation);

            // ✅ Generate token with coordinates included
            return new EmployeeLoginResponse
            {
                EmployeeId = employee.EmployeeId,
                FullName = employee.FullName,
                Email = employee.Email,
                Token = _tokenHelper.GenerateEmployeeJwt(
                    employee.EmployeeId,
                    employee.FullName,
                    employee.Email,
                    employee.CompanyId,
                    lat,
                    lon
                ),
                Message = "Login successful.",
                Latitude = lat,
                Longitude = lon
            };
        }

        public async Task<EmployeeLogin?> GetByWorkEmailAsync(string workEmail)
        {
            return await _userRepo.GetByWorkEmailAsync(workEmail);
        }


        public async Task<IEnumerable<UserDTO>> GetAllUsersAsync()
        {
            var users = await _userRepo.GetAllUsersAsync(); // make sure CompanyId is selected
            return users.Select(u => new UserDTO
            {
                UserId = u.UserId,
                Name = u.Name,
                EmailOrPhone = u.EmailOrPhone,
                Role = u.Role,
                IsVerified = u.IsVerified,
                CreatedAt = u.CreatedAt,
                ProfileImageUrl = u.ImageUrl, // optional
                CompanyId = u.CompanyId       // make sure this field exists in your DB model
            });
        }


        private async Task GrantAllPermissionsForUserAsync(int userId, int companyId)
        {
            if (companyId == null || companyId == 0)
                return; // skip until company is created
            // 1. Get all modules of the company
            var modules = await _moduleRepo.GetAllAsync(companyId);

            // 2. For each module, insert a Permission record with full access
            foreach (var module in modules)
            {
                var permission = new Permission
                {
                    AdminUserId = userId,
                    ModuleId = module.ModuleId,
                    CanView = true,
                    CanCreate = true,
                    CanEdit = true,
                    CanDelete = true,
                    CreatedAt = DateTime.UtcNow
                };

                await _permissionRepo.CreateAsync(permission);
            }
        }


        public async Task<UserWithEmployeesDTO?> GetAllEmployeesByUserIdAsync(int userId)
        {
            var jsonResult = await _userRepo.GetAllEmployeeByUserId(userId);

            if (string.IsNullOrWhiteSpace(jsonResult) || jsonResult == "{}")
                return null;

            try
            {
                using var doc = JsonDocument.Parse(jsonResult);
                var root = doc.RootElement;

                var userDto = new UserWithEmployeesDTO
                {
                    UserId = root.GetProperty("UserId").GetInt32(),
                    UserName = root.GetProperty("UserName").GetString() ?? string.Empty,
                    Employees = new List<EmployeeDTO>()
                };

                if (root.TryGetProperty("Employees", out var employeesJson) && employeesJson.ValueKind == JsonValueKind.Array)
                {
                    foreach (var empJson in employeesJson.EnumerateArray())
                    {
                        userDto.Employees.Add(new EmployeeDTO
                        {
                            EmployeeId = empJson.GetProperty("EmployeeId").GetInt32(),
                            EmployeeName = empJson.GetProperty("EmployeeName").GetString() ?? string.Empty
                        });
                    }
                }

                return userDto;
            }
            catch
            {
                return null; // optional: log error
            }
        }


        // Simple fix: close objects/arrays if truncated
        private string AutoFixJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return "{}";

            json = json.Trim();

            // Ensure root object starts with { and ends with }
            if (!json.StartsWith("{")) json = "{" + json;
            if (!json.EndsWith("}")) json = json + "}";

            // Ensure Employees array exists and is closed
            int empIndex = json.IndexOf("\"Employees\":");
            if (empIndex >= 0)
            {
                int arrStart = json.IndexOf("[", empIndex);
                int arrEnd = json.LastIndexOf("]", empIndex);
                if (arrStart >= 0 && arrEnd < arrStart)
                    json += "]"; // close array if missing
            }

            return json;
        }
    }
}
