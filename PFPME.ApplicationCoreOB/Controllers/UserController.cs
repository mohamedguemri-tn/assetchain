using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Entities;
using System.Security.Claims;

namespace PFPME.ApplicationCoreOB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly UserManager<PFPmeUser> _userManager;

        public UserController(UserManager<PFPmeUser> userManager)
        {
            _userManager = userManager;
        }

        [AllowAnonymous]
        [HttpGet("check-email/{email}")]
        public async Task<ActionResult<bool>> CheckEmail(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            return Ok(user != null);
        }

        [AllowAnonymous]
        [HttpGet("check-phone/{phone}")]
        public async Task<ActionResult<bool>> CheckPhone(string phone)
        {
            var userWithPhone = await _userManager.Users
                .FirstOrDefaultAsync(u => u.PhoneNumber == phone);
            return Ok(userWithPhone != null);
        }

        [HttpGet("info/{id}")]
        public async Task<IActionResult> GetUserInfo(string id)
        {
            var requestingUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var isGouvernant = User.IsInRole("ADMIN");

            if (requestingUserId != id && !isGouvernant)
            {
                return Forbid("You are not authorized to access this user's information.");
            }

            var user = await _userManager.Users
                .Include(u => u.PFPmeProprit) // make sure your User entity has navigation property
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return NotFound("User not found.");

            var userInfo = new
            {
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                user.UserName,
                user.PhoneNumber,
                user.Birthday,
                PFPmeInfo = user.PFPmePropritId != null && user.PFPmeProprit != null
                    ? new
                    {
                        user.PFPmeProprit.Id,
                        user.PFPmeProprit.NomAbreg,
                        user.PFPmeProprit.NomCompl,
                        user.PFPmeProprit.Ville,
                        user.PFPmeProprit.Pays,
                        user.PFPmeProprit.Adres,
                        user.PFPmeProprit.NomContact,
                        user.PFPmeProprit.Email,
                        user.PFPmeProprit.Site,
                        user.PFPmeProprit.Tel,
                        DatFondation = user.PFPmeProprit.DatFondn
                    }
                    : null
            };

            return Ok(userInfo);
        }


        [HttpGet("all-users")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> GetAllUsersInfo()
        {
            var users = _userManager.Users.ToList();
            var result = new List<PendingUserModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                result.Add(new PendingUserModel(
                    id: Guid.Parse(user.Id),
                    userName: user.UserName,
                    email: user.Email,
                    firstName: user.FirstName,
                    lastName: user.LastName,
                    birthday: user.Birthday,
                    role: roles.FirstOrDefault() ?? "N/A",
                    dahCreation: user.createdAt
                ));
            }

            return Ok(result);
        }


    }
}
