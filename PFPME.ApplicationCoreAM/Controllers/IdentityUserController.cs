using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PFPME.Helpers.User;
using PFPME.Models;
using PFPME.Models.Obtenir;
using PFPME.Models.Supprimer;
using PFPME.Persistence.Entities;
using PFPME.ServicesCore.Interfaces.Justificatif.Ajouter;
using PFPME.ServicesCore.Interfaces.Mailing.Ajouter;
using PFPME.ServicesCore.Interfaces.Proprietaire.Ajouter;
using PFPME.ServicesCore.Interfaces.User.Jwt;
using PFPME.ServicesCore.Services.Mailing.Ajouter;
using PFPME.ServicesCore.Services.User.Jwt; 
using System.Security.Claims;


namespace PFPME.ApplicationCoreAM.Controllers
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
        private readonly IJwtService _jwtService = jwtService;
        private readonly AuthConfiguration _authConfig = authOptions.Value;
        private readonly RoleManager<PFPmeRole> _roleManager = roleManager;

        [HttpPost("register")]
        public async Task<IActionResult> Register(
     [FromForm] RegisterModel model,
     [FromServices] IMailingService emailService,
     [FromServices] IProprietaireService _proprietaireService,
     [FromServices] IJustificatifService _justificatifService)
        {
            var user = new PFPmeUser
            {
                UserName = model.Email,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Birthday = model.Birthday
            };

            if (model.RequestedRole == "GERANT_PME")
            {
                user.IsApproved = true;
                user.approvedAt = DateTime.UtcNow;
            }

            if (!string.IsNullOrWhiteSpace(model.RequestedRole))
            {
                var roleExists = await _roleManager.RoleExistsAsync(model.RequestedRole);
                if (!roleExists && model.RequestedRole != "AUTRE")
                {
                    return BadRequest(new { message = $"Le rôle '{model.RequestedRole}' n'existe pas." });
                }
            }

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                var erreurs = result.Errors.Select(e => e.Description);
                return BadRequest(new { message = "Échec de l'inscription.", erreurs });
            }

            if (!string.IsNullOrWhiteSpace(model.RequestedRole))
            {

                var roleResult = await _userManager.AddToRoleAsync(user, model.RequestedRole);
                if (!roleResult.Succeeded)
                {
                    var erreurs = roleResult.Errors.Select(e => e.Description);
                    return BadRequest(new { message = "L'utilisateur a été créé, mais l'ajout au rôle a échoué.", erreurs });
                }
            }

            // Send appropriate email
            if (!user.IsApproved)
            {
                await emailService.SendAccountPendingEmailAsync(model.Email);
            }
            else
            {
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                await emailService.SendAccountApprovalEmailAsync(user, token);
            }

            // If user is also creating a PME
            if (model.isProprietaire && model.PmeData is not null)
            {
                var pmeModel = new PFPME.Models.Envoyer.ProprietaireModel
                {
                    NomAbreger = model.PmeData.NomAbreger,
                    NomComplet = model.PmeData.NomComplet,
                    NumFiscal = model.PmeData.NumFiscal,
                    Adresse = model.PmeData.Adresse,
                    Ville = model.PmeData.Ville,
                    Pays = model.PmeData.Pays,
                    NomContact = model.PmeData.NomContact,
                    Courriel = model.PmeData.Courriel,
                    Site = model.PmeData.Site,
                    Telephone = model.PmeData.Telephone,
                    DatFondation = model.PmeData.DatFondation,
                    IdTypeProprietaire = model.PmeData.IdTypeProprietaire,
                    IdSecteurActivite = model.PmeData.IdSecteurActivite,
                    Statut = model.PmeData.Statut,
                    UtilsCreation = !string.IsNullOrWhiteSpace(user.Email) ? user.Email : "unknown",
                    isApproved = false
                };

                var pmeId = await _proprietaireService.Ajouter(pmeModel);

                if (pmeId == null)
                    return BadRequest(new { message = "Erreur lors de la création de la PME." });

                user.PFPmePropritId = pmeId.Value;
                user.IsProprietaire = true; 
                await _userManager.UpdateAsync(user);
                if (model.Justificatifs?.Count > 0)
                {
                    var documentTypes = model.Justificatifs
                        .Select((j, index) => new { Index = index.ToString(), j.DocumentType })
                        .ToDictionary(x => x.Index, x => x.DocumentType ?? "Autre");

                    var uploadedJustificatifs = await _justificatifService.UploadJustificatifsAsync(
                        model.Justificatifs.Select(j => j.File).ToList(),
                        user.Id,
                        user.PFPmePropritId,
                        documentTypes);
                }
            }



            // If just joining a PME
            if (!model.isProprietaire && model.SelectedPmeId.HasValue)
            {
                var pmeId = await _proprietaireService.ajouterMembreAsync(model.SelectedPmeId.Value, user);
                if ( pmeId !=null)
                {
                    user.PFPmePropritId = pmeId.Value;
var updateResult = await _userManager.UpdateAsync(user);
if (!updateResult.Succeeded)
{
    // Log errors or return bad request for debugging
    var errors = updateResult.Errors.Select(e => e.Description);
    return BadRequest(new { message = "Erreur lors de la mise à jour de l'utilisateur.", errors });
}                }



            }
            if (!model.isProprietaire)
            {
                if (model.Justificatifs?.Count > 0)
                {
                    var documentTypes = model.Justificatifs
                        .Select((j, index) => new { Index = index.ToString(), j.DocumentType })
                        .ToDictionary(x => x.Index, x => x.DocumentType ?? "Autre");

                    var uploadedJustificatifs = await _justificatifService.UploadJustificatifsAsync(
                        model.Justificatifs.Select(j => j.File).ToList(),
                        user.Id,
                        null,
                        documentTypes);
                }
            }

            return Ok(new { message = "Utilisateur inscrit avec succès." });
        }





        [HttpPost("activate")]
        public async Task<IActionResult> ActivateAccount([FromBody] ActivateAccountModel model)
        {
            
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
            {
                return NotFound(new { message = "Utilisateur introuvable" });
            }

           // var decodedToken = System.Web.HttpUtility.UrlDecode(model.Token);
            var result = await _userManager.ConfirmEmailAsync(user, model.Token);

            if (result.Succeeded)
            {
                return Ok(new { message = "Compte activé avec succès" });
            }

            return BadRequest(new { message = "Le lien d’activation est invalide ou expiré", errors = result.Errors });
        }

        [HttpPost("request-password-reset")]
        public async Task<IActionResult> RequestPasswordReset([FromBody] ForgotPasswordModel request, [FromServices] IMailingService emailService)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
                return NotFound(new { message = "Aucun utilisateur avec cet email." });

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            await emailService.SendPasswordResetEmailAsync(user, token);

            return Ok(new { message = "Email de réinitialisation envoyé avec succès." });
        }

        [HttpPost("reject-pme/{email}")]
        public async Task<IActionResult> PmeRejection([FromBody] string reason, string email, [FromServices] IMailingService emailService)
        {



            await emailService.SendAccountRejectionEmailAsync(email, reason);

            return Ok(new { message = "Email de refus envoyé avec succès." });
        }

        [HttpPost("approve-pme/{email}")]
        public async Task<IActionResult> PmeApproval( string email, [FromServices] IMailingService emailService)
        {



            await emailService.sendPmeApprovalEmail(email);

            return Ok(new { message = "Email de refus envoyé avec succès." });
        }







        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
                return NotFound(new { message = "Utilisateur introuvable" });

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);

            if (!result.Succeeded)
                return BadRequest(new { message = "Échec de la réinitialisation du mot de passe", errors = result.Errors });

            return Ok(new { message = "Mot de passe réinitialisé avec succès." });
        }

        


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
                //return Unauthorized(new { message = "Mot de passe ou email incorrect." });
                return Unauthorized(new { message = " email incorrect." });


               if (!user.IsApproved)
            {
                return Unauthorized(new { message = "Votre compte n’a pas encore été approuvé par un gerant de la PME." });
            }

            if (!user.EmailConfirmed)
            {
                return Unauthorized(new { message = "Votre compte n’a pas encore été activé, veuillez verifier votre boite mail." });
            }
         

            var passwordValid = await _userManager.CheckPasswordAsync(user, model.Password);
            if (!passwordValid)
                return Unauthorized(new { message = "Mot de passe  incorrect." });
           // return Unauthorized(new { message = "Mot de passe ou email incorrect." });

            var roles = await _userManager.GetRolesAsync(user);
            var userRole = roles.FirstOrDefault() ?? "user";

            var role = await _roleManager.FindByNameAsync(userRole);
            var roleClaims = role != null ? await _roleManager.GetClaimsAsync(role) : new List<Claim>();

            var accessToken = _jwtService.GenerateJwtToken(user, userRole, roleClaims);
            var refreshToken = _jwtService.GenerateRefreshToken();


            // Store refresh token securely in DB
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);

            return Ok(new
            {
                accessToken,
                refreshToken
            });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] LogoutModel model)
        {
            var user = await _userManager.FindByIdAsync(model.id);
            if (user == null)
                return NotFound(new { message = "Utilisateur introuvable." });

            user.RefreshToken = null;
            user.RefreshTokenExpiryTime = null;

            await _userManager.UpdateSecurityStampAsync(user);

            await _userManager.UpdateAsync(user);

            return Ok(new { message = "Déconnexion réussie." });
        }



        [HttpPost("token/refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenModel model)
        {
            var principal = _jwtService.GetPrincipalFromExpiredToken(model.AccessToken);
            if (principal == null)
                return BadRequest(new { message = "Invalid access token." });

            var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
                return Unauthorized();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.RefreshToken != model.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
                return Unauthorized(new { message = "Invalid or expired refresh token." });

            var roles = await _userManager.GetRolesAsync(user);
            var role = await _roleManager.FindByNameAsync(roles.FirstOrDefault() ?? "user");
            var roleClaims = role != null ? await _roleManager.GetClaimsAsync(role) : new List<Claim>();

            var newAccessToken = _jwtService.GenerateJwtToken(user, role.Name, roleClaims);
            var newRefreshToken = _jwtService.GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);

            return Ok(new
            {
                accessToken = newAccessToken,
                refreshToken = newRefreshToken
            });
        }


        [HttpPut("update-email")]
        public async Task<IActionResult> UpdateEmail([FromBody] UpdateEmailModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
                return NotFound(new { message = "Utilisateur introuvable." });

            user.Email = model.NewEmail;
            user.UserName = model.NewEmail;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var erreurs = result.Errors.Select(e => e.Description);
                return BadRequest(new { message = "Échec de la mise à jour de l'adresse e-mail.", erreurs });
            }

            return Ok(new { message = "Adresse e-mail mise à jour avec succès." });
        }
    }
}
