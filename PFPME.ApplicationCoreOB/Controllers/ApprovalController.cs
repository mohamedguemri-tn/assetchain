using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Entities;


namespace PFPME.ApplicationCoreOB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   // [Authorize(Roles = "ADMIN")] 

    public class ApprovalController(
            UserManager<PFPmeUser> userManager
            ) : ControllerBase
    {
        private readonly UserManager<PFPmeUser> _userManager = userManager;    

        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingUsers()
        {


            var users = _userManager.Users
                .Where(u => !u.IsApproved)
                .ToList();

            var pendingUsers = new List<PendingUserModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                if (roles.Contains("MODERATEUR_PME") || roles.Contains("GERANT_PME"))
                    continue;

                pendingUsers.Add(new PendingUserModel
                (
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

            return Ok(pendingUsers);
        }

        [HttpGet("pending/pme/{id}")]
        public async Task<IActionResult> GetPendingUsersForPme(int id)
        {


            var users = _userManager.Users
                .Where(u => !u.IsApproved && u.PFPmePropritId == id)
                .ToList();

            var pendingUsers = new List<PendingUserModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                pendingUsers.Add(new PendingUserModel
                (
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

            return Ok(pendingUsers);
        }


        [HttpGet("pending/{id}")]
        public async Task<IActionResult> getUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            var roles = await _userManager.GetRolesAsync(user);
            var pendingUser = new PendingUserModel(
                    id: Guid.Parse(user.Id),
                    userName: user.UserName,
                    email: user.Email,
                    firstName: user.FirstName,
                    lastName: user.LastName,
                    birthday: user.Birthday,
                    role: roles.FirstOrDefault() ?? "N/A",
                    dahCreation: user.createdAt
                );

            return Ok(pendingUser);
        }
    }
}