using Microsoft.AspNetCore.Identity;
using PFPME.Persistence.Entities;
using A = PFPME.ServicesCore.Interfaces.TypeProprietaire.Ajouter;
using M = PFPME.ServicesCore.Interfaces.TypeProprietaire.Modifier;

namespace PFPME.ApplicationCoreAM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TypeProprietaireController(
        A.ITypeProprietaireService sAjouter,
        M.ITypeProprietaireService sModifier,
        RoleManager<PFPmeRole> roleManager) : ControllerBase
    {
        private readonly A.ITypeProprietaireService _sAjouter = sAjouter;
        private readonly M.ITypeProprietaireService _sModifier = sModifier;
        private readonly RoleManager<PFPmeRole> _roleManager = roleManager;

        [HttpPost(Helpers.ConstanteAPI.Ajouter)]
        public async Task<IActionResult> Ajouter([FromBody] TypeProprietaireModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _sAjouter.Ajouter(model);

            if (!string.IsNullOrWhiteSpace(model.Libelle))
            {
                // Normalize accents, remove diacritics, replace spaces, and uppercase
                var roleName = model.Libelle
                    .Normalize(System.Text.NormalizationForm.FormD)
                    .Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
                    .Aggregate("", (s, c) => s + c)
                    .Replace(" ", "_")
                    .ToUpper();
                if (model.Institution==false)
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    var roleResult = await _roleManager.CreateAsync(new PFPmeRole(roleName));
                    if (!roleResult.Succeeded)
                    {
                        return BadRequest(new { Message = "Type created, but role creation failed", Errors = roleResult.Errors });
                    }

                }
            }

            return Ok(result);
        }


        [HttpPut(Helpers.ConstanteAPI.Modifier)]
        public async Task<IActionResult> Modifier([FromBody] TypeProprietaireModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _sModifier.Modifier(model);

            return Ok(result);
        }
    }
}
