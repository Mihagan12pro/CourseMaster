using CourseMaster.Application.Auth;
using CourseMaster.Application.Auth.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace CourseMaster.Infrastructure.Security.Services
{
    internal class JwtService : IJwtService
    {
        private readonly JwtSymmetric _jwtSymmetric;

        public string CreateJwtSymmetric(CreateSymmetricTokenDto createTokenDto)
        {
            var claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString(),

                [JwtRegisteredClaimNames.Aud] = _jwtSymmetric.Audience
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwtSymmetric.SecretKey)
            );
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            int minutes = _jwtSymmetric.ExpirationMinutes;

            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, createTokenDto.UserId.ToString()),

                    new Claim("role", createTokenDto.Role.ToString())
                }),

                Issuer = _jwtSymmetric.Issuer,
                Expires = DateTime.UtcNow.AddMinutes(minutes),
                Claims = claims,
                SigningCredentials = creds,
            };

            var tokenString = new JsonWebTokenHandler().CreateToken(descriptor);

            return tokenString;
        }

        public JwtService(IOptions<JwtSymmetric> jwtSymmetricOptions)
        {
            _jwtSymmetric = jwtSymmetricOptions.Value;
        }
    }
}
