using Microsoft.AspNetCore.Identity;
using PFPME.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.ServicesCore.Interfaces.User.Jwt
{
    public interface IJwtService
    {
        public string GenerateJwtToken(PFPmeUser user, string userRole, IList<Claim> roleClaims);

        string GenerateRefreshToken();

        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);





    }
}
