using A = PFPME.ServicesCore.Interfaces.Statut.Ajouter;
using M = PFPME.ServicesCore.Interfaces.Statut.Modifier;

namespace PFPME.ApplicationCoreAM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatutController(
        A.IStatutService sAjouter,
        M.IStatutService sModifier) : ControllerBase
    {
        private readonly A.IStatutService _sAjouter = sAjouter;
        private readonly M.IStatutService _sModifier = sModifier;

        [HttpPost(Helpers.ConstanteAPI.Ajouter)]
        public async Task<IActionResult> Ajouter([FromBody] StatutModel model)
        {
            var result = await _sAjouter.Ajouter(model);
            return Ok(result);
        }

        [HttpPut(Helpers.ConstanteAPI.Modifier)]
        public async Task<IActionResult> Modifier([FromBody] StatutModel model)
        {
            var result = await _sModifier.Modifier(model);
            return Ok(result);
        }
    }
}