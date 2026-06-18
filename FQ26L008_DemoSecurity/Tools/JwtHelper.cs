using FQ26L008_DemoSecurity.Domains.Security;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FQ26L008_DemoSecurity.Tools
{
    public class JwtHelper(IOptions<JwtSettings> jwtOptions)
    {
        private readonly JwtSettings _jwtOptions = jwtOptions.Value;

        public string GenerateJwtToken(string email, string role)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Email, email ),
                new Claim(ClaimTypes.Role, role),
                new Claim("AppKey", "5184d8e4d6qd8z4d38ez4dez4d3z4d"),
                new Claim(JwtRegisteredClaimNames.Sub, $"user{email}"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _jwtOptions.Issuer,
                audience: _jwtOptions.Audience,
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
