using A = PFPME.ServicesCore.Interfaces.TypeActif.Ajouter;
using M = PFPME.ServicesCore.Interfaces.TypeActif.Modifier;

namespace PFPME.ApplicationCoreAM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TypeActifController(
        A.ITypeActifService sAjouter,
        M.ITypeActifService sModifier) : ControllerBase
    {
        private readonly A.ITypeActifService _sAjouter = sAjouter;
        private readonly M.ITypeActifService _sModifier = sModifier;

        [HttpPost(Helpers.ConstanteAPI.Ajouter)]
        public async Task<IActionResult> Ajouter([FromBody] TypeActifModel model)
        {
            var result = await _sAjouter.Ajouter(model);
            return Ok(result);
        }

        [HttpPut(Helpers.ConstanteAPI.Modifier)]
        public async Task<IActionResult> Modifier([FromBody] TypeActifModel model)
        {
            var result = await _sModifier.Modifier(model);
            return Ok(result);
        }
    }
}