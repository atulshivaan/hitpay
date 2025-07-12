using HIT.API.Models;
using HIT.BLL.Interfaces;
using HIT.BLL.Services;
using HIT.Common.DTOs.Auth;
using HIT.Common.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/user-auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("signup")]
        [ProducesResponseType(typeof(SignupResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Signup([FromBody] SignupRequest request)
        {
            var result = await _authService.SignupAsync(request);
            return Ok(result);
        }

        [HttpPost("verify-otp")]
        [ProducesResponseType(typeof(AuthResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> VerifyOtp([FromBody][Required] OtpVerifyRequest request)
        {
            var result = await _authService.VerifyOtpAsync(request);
            return Ok(result);
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Login([FromBody][Required] LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);
            return Ok(result);
        }

        [HttpPost("send-login-otp")]
        [ProducesResponseType(typeof(BaseResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> SendOtpForLogin([FromBody][Required] LoginOtpRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.EmailOrPhone))
                return BadRequest(new { message = "Email or Phone is required." });

            var response = await _authService.SendOtpForLoginAsync(request.EmailOrPhone);
            return Ok(response);
        }

        [HttpPost("login-with-otp")]
        [ProducesResponseType(typeof(AuthResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> LoginWithOtp([FromBody][Required] OtpLoginRequest request)
        {
            var response = await _authService.LoginWithOtpAsync(request);
            return Ok(response);
        }

        [HttpPost("forgot-password")]
        [ProducesResponseType(typeof(BaseResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> ForgotPassword([FromBody][Required] ForgotPasswordRequest request)
        {
            var response = await _authService.ForgotPasswordAsync(request);
            return Ok(response);
        }

        [HttpPost("verify-reset-otp")]
        [ProducesResponseType(typeof(BaseResponseWithResetToken), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> VerifyResetOtp([FromBody][Required] OtpVerifyRequest request)
        {
            var result = await _authService.VerifyResetOtpAndGetTokenAsync(request);
            return Ok(result);
        }

        [HttpPost("reset-password-with-token")]
        [ProducesResponseType(typeof(BaseResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> ResetPasswordWithToken([FromBody][Required] ResetWithTokenRequest request)
        {
            var response = await _authService.ResetPasswordWithTokenAsync(request);
            return Ok(response);
        }

        [HttpPost("refresh-token")]
        [ProducesResponseType(typeof(AuthResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> RefreshToken([FromBody][Required] RefreshTokenRequest request)
        {
            var result = await _authService.RefreshAccessTokenAsync(request.RefreshToken);
            return Ok(result);
        }

        [HttpPost("logout")]
        [ProducesResponseType(typeof(BaseResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Logout([FromBody][Required] LogoutRequest request)
        {
            var response = await _authService.LogoutAsync(request.RefreshToken);
            return Ok(response);
        }

        [HttpPost("update-profile")]
        [ProducesResponseType(typeof(BaseResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> UpdateProfile([FromForm] UpdateProfileFormRequest formRequest)
        {
            var request = new UpdateProfileRequest
            {
                UserId = formRequest.UserId,
                Name = formRequest.Name,
                ImageStream = formRequest.Image?.OpenReadStream(),
                FileName = formRequest.Image?.FileName
            };

            var result = await _authService.UpdateProfileAsync(request);
            return Ok(result);
        }

        [HttpPost("resend-otp")]
        [ProducesResponseType(typeof(BaseResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> ResendOtp([FromBody][Required] ResendOtpRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.EmailOrPhone))
                return BadRequest(new { message = "Email or Phone is required." });

            var response = await _authService.ResendOtpAsync(request.EmailOrPhone, request.Purpose);
            return Ok(response);
        }
    }
}
