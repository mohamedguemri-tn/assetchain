using A = PFPME.ServicesCore.Interfaces.StandardToken.Ajouter;
using M = PFPME.ServicesCore.Interfaces.StandardToken.Modifier;

namespace PFPME.ApplicationCoreAM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StandardController(
        A.IStandardTokenService sAjouter,
        M.IStandardTokenService sModifier) : ControllerBase
    {
        private readonly A.IStandardTokenService _sAjouter = sAjouter;
        private readonly M.IStandardTokenService _sModifier = sModifier;

        [HttpPost(Helpers.ConstanteAPI.Ajouter)]
        public async Task<IActionResult> Ajouter([FromBody] StandardTokenModel model)
        {
            var result = await _sAjouter.Ajouter(model);
            return Ok(result);
        }

        [HttpPost(Helpers.ConstanteAPI.Ajouter + "-list")]
        public async Task<IActionResult> Ajouter([FromBody] List<StandardTokenModel> models)
        {
            var result = await _sAjouter.Ajouter(models);
            return Ok(result);
        }

        [HttpPut(Helpers.ConstanteAPI.Modifier)]
        public async Task<IActionResult> Modifier([FromBody] StandardTokenModel model)
        {
            var result = await _sModifier.Modifier(model);
            return Ok(result);
        }

        [HttpPut(Helpers.ConstanteAPI.Modifier + "-list")]
        public async Task<IActionResult> Modifier([FromBody] List<StandardTokenModel> models)
        {
            var result = await _sModifier.Modifier(models);
            return Ok(result);
        }
    }
}