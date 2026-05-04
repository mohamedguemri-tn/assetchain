using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PFPME.Helpers.User;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.ServicesCore.Interfaces.Mailing.Ajouter;
using PFPME.ServicesCore.Interfaces.User.Jwt;

namespace PFPME.ApplicationCoreOB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IdentityUserController(
            UserManager<PFPmeUser> userManager,
            IJwtService jwtService,
            IOptions<AuthConfiguration> authOptions,
            RoleManager<PFPmeRole> roleManager) : ControllerBase
    {
        private readonly UserManager<PFPmeUser> _userManager = userManager;

        [HttpGet("check-email/{email}")]
        public async Task<ActionResult<bool>> CheckEmail(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            return Ok(user != null);
        }

        [HttpGet("check-phone/{phone}")]
        public async Task<ActionResult<bool>> CheckPhone(string phone)
        {
            var userWithPhone = await _userManager.Users
                .FirstOrDefaultAsync(u => u.PhoneNumber == phone);
            return Ok(userWithPhone != null);
        }

    }

}