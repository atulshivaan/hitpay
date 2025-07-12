using BCrypt.Net;
using HIT.BLL.Interfaces;
using HIT.Common.DTOs;
using HIT.Common.DTOs.Auth;
using HIT.Common.DTOs.Employee;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using System.Text.RegularExpressions;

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
            ITokenManager tokenManager)
        {
            _userRepo = userRepo;
            _otpRepo = otpRepo;
            _tokenHelper = tokenHelper;
            _emailService = emailService;
            _smsService = smsService;
            _cloudinaryService = cloudinaryService;
            _tokenManager = tokenManager;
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
                Message = "OTP verified and user activated."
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
    }
}
