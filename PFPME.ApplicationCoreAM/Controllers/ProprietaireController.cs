using A = PFPME.ServicesCore.Interfaces.Proprietaire.Ajouter;
using M = PFPME.ServicesCore.Interfaces.Proprietaire.Modifier;

namespace PFPME.ApplicationCoreAM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProprietaireController(
        A.IProprietaireService sAjouter,
        M.IProprietaireService sModifier) : ControllerBase
    {
        private readonly A.IProprietaireService _sAjouter = sAjouter;
        private readonly M.IProprietaireService _sModifier = sModifier;

        [HttpPost(Helpers.ConstanteAPI.Ajouter)]
        public async Task<IActionResult> Ajouter([FromBody] ProprietaireModel model)
        {
            var result = await _sAjouter.Ajouter(model);
            return Ok(result);
        }

        [HttpPut(Helpers.ConstanteAPI.Modifier)]
        public async Task<IActionResult> Modifier([FromBody] ProprietaireModel model)
        {
            var result = await _sModifier.Modifier(model);
            return Ok(result);
        }
    }
}