using A = PFPME.ServicesCore.Interfaces.SecteurActivite.Ajouter;
using M = PFPME.ServicesCore.Interfaces.SecteurActivite.Modifier;

namespace PFPME.ApplicationCoreAM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SecteurActiviteController(
        A.ISecteurActiviteService sAjouter,
        M.ISecteurActiviteService sModifier) : ControllerBase
    {
        private readonly A.ISecteurActiviteService _sAjouter = sAjouter;
        private readonly M.ISecteurActiviteService _sModifier = sModifier;

        [HttpPost(Helpers.ConstanteAPI.Ajouter)]
        public async Task<IActionResult> Ajouter([FromBody] SecteurActiviteModel model)
        {
            model.UtilsCreation = "Admin";
            var result = await _sAjouter.Ajouter(model);
            return Ok(result);
        }

        [HttpPut(Helpers.ConstanteAPI.Modifier)]
        public async Task<IActionResult> Modifier([FromBody] SecteurActiviteModel model)
        {
            model.UtilsCreation = "Admin";
            var result = await _sModifier.Modifier(model);
            return Ok(result);
        }
    }
}