using A = PFPME.ServicesCore.Interfaces.ParametreBlockchain.Ajouter;
using M = PFPME.ServicesCore.Interfaces.ParametreBlockchain.Modifier;

namespace PFPME.ApplicationCoreAM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParametreController(
        A.IParmBlockchainService sAjouter,
        M.IParmBlockchainService sModifier) : ControllerBase
    {
        private readonly A.IParmBlockchainService _sAjouter = sAjouter;
        private readonly M.IParmBlockchainService _sModifier = sModifier;

        [HttpPost(Helpers.ConstanteAPI.Ajouter)]
        public async Task<IActionResult> Ajouter([FromBody] ParmBlockchainModel model)
        {
            var result = await _sAjouter.Ajouter(model);
            return Ok(result);
        }

        [HttpPut(Helpers.ConstanteAPI.Modifier)]
        public async Task<IActionResult> Modifier([FromBody] ParmBlockchainModel model)
        {
            var result = await _sModifier.Modifier(model);
            return Ok(result);
        }
    }
}