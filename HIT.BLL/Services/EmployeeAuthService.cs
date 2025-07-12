using HIT.BLL.Interfaces;
using HIT.Common.DTOs.Auth;
using HIT.Common.DTOs.Employee;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Models.Employee;
using System.Text.Json;
using System.Threading.Tasks;

namespace HIT.BLL.Services
{
    public class EmployeeAuthService : IEmployeeAuthService
    {
        private readonly IEmployeeLoginRepository _loginRepo;
        private readonly ITokenHelper _tokenHelper;

        public EmployeeAuthService(IEmployeeLoginRepository loginRepo, ITokenHelper tokenHelper)
        {
            _loginRepo = loginRepo;
            _tokenHelper = tokenHelper;
        }

        public async Task<BaseResponse> SetupEmployeePasswordAsync(SetupPasswordRequest request)
        {
            if (string.IsNullOrEmpty(request.Token) || string.IsNullOrEmpty(request.NewPassword))
                throw new Exception("Token and password are required.");

            string decryptedJson;
            try
            {
                decryptedJson = AesEncryptionHelper.DecryptQueryString(request.Token);
            }
            catch
            {
                throw new Exception("Invalid token.");
            }

            var payload = JsonSerializer.Deserialize<SetupPasswordPayload>(decryptedJson)
                ?? throw new Exception("Failed to parse token.");

            if (payload.Expiry < DateTime.UtcNow)
                throw new Exception("Setup link has expired.");

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            await _loginRepo.SavePasswordAsync(payload.EmployeeId, hashedPassword);

            return new BaseResponse { Message = "Password set successfully." };
        }

        public async Task<EmployeeLoginResponse> EmployeeLoginAsync(EmployeeLoginRequest request)
        {
            if (string.IsNullOrEmpty(request.WorkEmail) || string.IsNullOrEmpty(request.Password))
                throw new Exception("Email and password are required.");

            // 👇 Get login info + employee full name in one go
            var login = await _loginRepo.GetLoginWithEmployeeInfoAsync(request.WorkEmail)
                ?? throw new Exception("Login not found.");

            var isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, login.PasswordHash);
            if (!isPasswordValid)
                throw new Exception("Invalid password.");

            // 👇 Generate token using helper
            var token = _tokenHelper.GenerateEmployeeJwt(login.EmployeeId, login.Email);

            return new EmployeeLoginResponse
            {
                EmployeeId = login.EmployeeId,
                FullName = login.FullName,
                WorkEmail = login.Email,
                Token = token,
                Message = "Login successful."
            };
        }
    }
}
