

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Exchangable_App.Application.Common;
using Exchangable_App.Application.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;


namespace Exchangable_App.Application.Services
{
    public class JwtService : IjwtService
    {
        private readonly JwtSettings _jwtSettings;

        public JwtService(IOptions<JwtSettings> jwtSettings)
        {
            _jwtSettings = jwtSettings.Value;
        }

        public string GenerateToken(string userId, string Email)
        {
            var claims = new[]
            {
               new Claim(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub, userId),
               new Claim(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Email, Email ?? string.Empty),
               new Claim(ClaimTypes.NameIdentifier, userId)
           }; 
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
           issuer: _jwtSettings.Issuer,
           audience: _jwtSettings.Audience,
           claims: claims,
           expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes),
           signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
}
