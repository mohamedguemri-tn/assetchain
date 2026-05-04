using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PFPME.Helpers.Enums;
using PFPME.Persistence.Entities;

using S = PFPME.ServicesCore.Interfaces.Proprietaire.Supprimer;

namespace PFPME.ApplicationCoreSP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
  //  [Authorize(Roles = "ADMIN")]
    public class ApprovalController : ControllerBase
    {
        private readonly UserManager<PFPmeUser> _userManager;
        private readonly S.IProprietaireService _sSupprimer;

        public ApprovalController(UserManager<PFPmeUser> userManager, S.IProprietaireService sSupprimer)
        {
            _userManager = userManager;
            _sSupprimer = sSupprimer;
        }


        //   [Authorize(Roles = "ADMIN")]
        [HttpDelete("reject/pmes/{pmeId}")]
        public async Task<IActionResult> RejectPme(

int pmeId
)
        {

            var result = await _sSupprimer.SupprimerId(pmeId);

            if (result == DbResult.ERROR)
            {
                return BadRequest(new { message = "Erreur lors du refus de la pme." });
            }


            return Ok(new { message = "PME refusé et email envoyé." });
        }



    }
}
