using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PFPME.Persistence.Entities;
using System.Linq;
using System.Threading.Tasks;
using PFPME.ServicesCore.Interfaces.Mailing.Ajouter;

using A = PFPME.ServicesCore.Interfaces.Proprietaire.Ajouter;
using M = PFPME.ServicesCore.Interfaces.Proprietaire.Modifier;
using B = PFPME.ServicesCore.Interfaces.Proprietaire.Obtenir;
using S = PFPME.ServicesCore.Interfaces.Proprietaire.Supprimer;
using PFPME.Helpers.Enums;


namespace PFPME.ApplicationCoreAM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApprovalController : ControllerBase
    {
        private readonly A.IProprietaireService _sAjouter ;
        private readonly M.IProprietaireService _sModifier;
        private readonly B.IProprietaireService _sObtenir;
        private readonly UserManager<PFPmeUser> _userManager;
        private readonly IConfiguration _configuration;


        public ApprovalController(UserManager<PFPmeUser> userManager, IConfiguration configuration, A.IProprietaireService sAjouter, M.IProprietaireService sModifier, B.IProprietaireService sObtenir)
        {
            _userManager = userManager;
            _sAjouter = sAjouter;
            _sModifier = sModifier;
            _sObtenir = sObtenir;
            _configuration = configuration;
        }

    //    [Authorize(Roles = "GERANT_PME")]
        [HttpPost("reject/user/{userId}")]
        public async Task<IActionResult> RejectUser(
    string userId,
    [FromBody] RejectionModel model,
    [FromServices] IMailingService emailService,
    [FromServices] UserManager<PFPmeUser> userManager)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound(new { message = "Utilisateur introuvable." });

            if (user.IsApproved)
                return BadRequest(new { message = "L'utilisateur a déjà été approuvé et ne peut pas être refusé." });


            var result = await userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description);
                return BadRequest(new { message = "Erreur lors du refus de l'utilisateur.", errors });
            }

            await emailService.SendAccountRejectionEmailAsync(user.Email, model.reason);

            return Ok(new { message = "Utilisateur refusé et email envoyé." });
        }


      //  [Authorize(Roles = "GERANT_PME")]
        [HttpPost("approve/user/{userId}")]
        public async Task<IActionResult> ApproveUser(string userId, [FromServices] IMailingService emailService, [FromServices] UserManager<PFPmeUser> userManager)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound(new { message = "Utilisateur introuvable." });

            if (user.IsApproved)
                return BadRequest(new { message = "L'utilisateur est déjà approuvé." });

            user.IsApproved = true;
            user.approvedAt = DateTime.Now;

            var updateResult = await userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                var erreurs = updateResult.Errors.Select(e => e.Description);
                return BadRequest(new { message = "Erreur lors de l'approbation.", erreurs });
            }

            var token = await userManager.GenerateEmailConfirmationTokenAsync(user);

            await emailService.SendAccountApprovalEmailAsync(user, token);

            return Ok(new { message = "Utilisateur approuvé et email envoyé." });
        }




      //  [Authorize(Roles = "ADMIN")]
        [HttpPost("approve/pme/{pmeId}")]
        public async Task<IActionResult> ApprovePME(int pmeId, [FromServices] IMailingService emailService, [FromServices] UserManager<PFPmeUser> userManager)
        {
            var pme = await _sObtenir.Obtenir(pmeId);
            if (pme == null)
                return NotFound(new { message = "PME introuvable." });

            if (pme.isApproved)
                return BadRequest(new { message = "la pme deja approve." });

            pme.isApproved = true;
            ProprietaireModel pm = new ProprietaireModel
            {
                Id = pme.Id,
                NomAbreger = pme.NomAbreger,
                NomComplet = pme.NomComplet,
                NumFiscal = pme.NumFiscal,
                PeutGererToken = pme.PeutGererToken,
                IdTypeProprietaire = pme.IdTypeProprietaire,
                IdSecteurActivite = pme.IdSecteurActivite,
                Adresse = pme.Adresse,
                isApproved = pme.isApproved,
                Ville = pme.Ville,
                Pays = pme.Pays,
                NomContact = pme.NomContact,
                Courriel = pme.Courriel,
                Site = pme.Site,
                Telephone = pme.Telephone,
                DatFondation = pme.DatFondation,
                Statut = pme.Statut,
                DahCreation = pme.DahCreation,
                UtilsCreation = pme.UtilsCreation,
                DahModification = pme.DahModification,
                UtilsModification = pme.UtilsModification
            };

            var updateResult = await _sModifier.Modifier(pm);
            if (updateResult == DbResult.ERROR)
            {
                return BadRequest(new { message = "Erreur lors de l'approbation." });
            }

           // var token = await userManager.GenerateEmailConfirmationTokenAsync(user);

           // var frontendBaseUrl = "http://localhost:4200";
           // await emailService.SendAccountApprovalEmailAsync(user, token, frontendBaseUrl);

            return Ok(new { message = "PME approuvé et email envoyé." });
        }

    }
}
