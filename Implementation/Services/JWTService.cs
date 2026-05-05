using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace Semester2class3.Implementation.Services
{
    public class JWTService
    {
        public string GenerateToken()
        {
            var SecretKey = "Thsgag";
            var SecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
            var signInCredentials = new SigningCredentials(SecurityKey,"HSfgsghahah7");

            var tokenObj = new JwtSecurityToken(
                issuer: "My Company",
                audience: "React",
                claims: [],
                signingCredentials: signInCredentials,
                expires: DateTime.UtcNow.AddMinutes(5)
                );

            var token = new JwtSecurityTokenHandler().WriteToken(tokenObj);
            return token;
        }
    }
}
