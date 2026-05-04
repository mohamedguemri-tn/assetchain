using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PFPME;
using PFPME.Helpers.User;
using PFPME.Persistence.Entities;
using PFPME.ServicesCore.Interfaces.User.Jwt;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace PFPME.ServicesCore.Services.User.Jwt
{
    public class JwtService : IJwtService
    {
        private readonly AuthConfiguration _authConfig;

        public JwtService(IOptions<AuthConfiguration> options)
        {
            _authConfig = options.Value;
        }

        public string GenerateJwtToken(PFPmeUser user, string userRole, IList<Claim> roleClaims)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_authConfig.Key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            List<Claim> claims = [
                new(JwtRegisteredClaimNames.Sub, user.Id!),
            new("userid", user.Id),
            new(ClaimTypes.Role, userRole),
            new("firstname", user.FirstName),
            new("lastname",user.LastName),
            new ("security_stamp", user.SecurityStamp)
            ];
            Console.WriteLine("id is ",user.PFPmePropritId);

            if (user.PFPmePropritId.HasValue)
            {
                Claim idClaim = new Claim("pfpmepropritid", user.PFPmePropritId.Value.ToString());
                claims.Add(idClaim);
            }


            foreach (var roleClaim in roleClaims)
            {
                claims.Add(new Claim(roleClaim.Type, roleClaim.Value));
            }

            var token = new JwtSecurityToken(
                issuer: _authConfig.Issuer,
                audience: _authConfig.Audience,
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            var randomBytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
                return Convert.ToBase64String(randomBytes);
            }
        }

        public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = true,
                ValidAudience = _authConfig.Audience,
                ValidateIssuer = true,
                ValidIssuer = _authConfig.Issuer,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_authConfig.Key)),
                ValidateLifetime = false // <-- This allows reading expired tokens
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            try
            {
                var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken validatedToken);

                if (validatedToken is JwtSecurityToken jwt &&
                    jwt.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    return principal;
                }

                return null;
            }
            catch
            {
                return null;
            }
        }
    }
}
