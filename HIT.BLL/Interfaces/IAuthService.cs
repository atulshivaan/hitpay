using HIT.Common.DTOs.Auth;
using HIT.DAL.Models;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces
{
    public interface IAuthService
    {
        Task<SignupResponse> SignupAsync(SignupRequest request);
        Task<AuthResponse> VerifyOtpAsync(OtpVerifyRequest request); // still needed for signup flow
        Task<BaseResponse> ForgotPasswordAsync(ForgotPasswordRequest request);

        // ✅ NEW FLOW: OTP verified once → reset token generated → used to reset password
        Task<BaseResponseWithResetToken> VerifyResetOtpAndGetTokenAsync(OtpVerifyRequest request);
        Task<BaseResponse> ResetPasswordWithTokenAsync(ResetWithTokenRequest request);

        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<BaseResponse> SendOtpForLoginAsync(string emailOrPhone);
        Task<AuthResponse> LoginWithOtpAsync(OtpLoginRequest request);

        Task<AuthResponse> RefreshAccessTokenAsync(string refreshToken);
        Task<BaseResponse> LogoutAsync(string refreshToken);

        Task<BaseResponse> UpdateProfileAsync(UpdateProfileRequest request);

        Task<BaseResponse> ResendOtpAsync(string emailOrPhone, string? purpose);

    }
}
