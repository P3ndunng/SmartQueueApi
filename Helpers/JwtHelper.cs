using Microsoft.IdentityModel.Tokens;
using SmartQueue.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SmartQueue.Helpers
{
    public class JwtHelper
    {
        private readonly IConfiguration _confiquration;

        public JwtHelper(IConfiguration configuration)
        {
            _confiquration = configuration;
        }

        public string GenerateToken(User user, int? patientId)
        {
            var key = _confiquration["Jwt:Key"];
            var issuer = _confiquration["Jwt:Issuer"];
            var audience = _confiquration["Jwt:Audience"];

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("PatientID", patientId?.ToString() ?? ""),
            };

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key!));
            var credential = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.Now.AddDays(7),
                signingCredentials : credential
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
