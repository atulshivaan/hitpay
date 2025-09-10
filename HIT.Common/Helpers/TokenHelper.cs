using DocumentFormat.OpenXml.Spreadsheet;
using HIT.Common.Interfaces;
using HIT.DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HIT.Common.Helpers
{
    public class TokenHelper : ITokenHelper
    {
        private readonly IConfiguration _config;

        public TokenHelper(IConfiguration config)
        {
            _config = config;
        }

        public string GenerateJwt(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.EmailOrPhone),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("CompanyId", user.CompanyId.ToString()),
                new Claim("Latitide" , user.Latitude.ToString()),
                new Claim("Longitude" , user.Longitude.ToString())
            };

            return GenerateToken(claims);
        }

        public string GenerateEmployeeJwt(int employeeId, string name, string email, int companyId, double latitude, double longitude) // Add companyId parameter
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, employeeId.ToString()),
                new Claim(ClaimTypes.Name, name),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, "Employee"),
                new Claim("CompanyId", companyId.ToString()),
                new Claim("Latitude", latitude.ToString()),
               new Claim("Longitude", longitude.ToString())

            };
            return GenerateToken(claims);
        }

        private string GenerateToken(IEnumerable<Claim> claims)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // Add method to extract CompanyId from token
        public int? GetCompanyIdFromToken(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var jwtToken = tokenHandler.ReadJwtToken(token);
                var companyIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "CompanyId");

                if (companyIdClaim != null && int.TryParse(companyIdClaim.Value, out int companyId))
                {
                    return companyId;
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        // Add method to extract CompanyId from HttpContext
        public int? GetCompanyIdFromHttpContext(HttpContext httpContext)
        {
            var companyIdClaim = httpContext.User?.FindFirst("CompanyId");
            if (companyIdClaim != null && int.TryParse(companyIdClaim.Value, out int companyId))
            {
                return companyId;
            }
            return null;
        }
    }
}