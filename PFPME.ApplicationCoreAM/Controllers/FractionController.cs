using A = PFPME.ServicesCore.Interfaces.FractionToken.Ajouter;
using M = PFPME.ServicesCore.Interfaces.FractionToken.Modifier;

namespace PFPME.ApplicationCoreAM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FractionController(
        A.IFractionTokenService sAjouter,
        M.IFractionTokenService sModifier) : ControllerBase
    {
        private readonly A.IFractionTokenService _sAjouter = sAjouter;
        private readonly M.IFractionTokenService _sModifier = sModifier;

        [HttpPost(Helpers.ConstanteAPI.Ajouter)]
        public async Task<IActionResult> Ajouter([FromBody] FractionTokenModel model)
        {
            var result = await _sAjouter.Ajouter(model);
            return Ok(result);
        }

        [HttpPost(Helpers.ConstanteAPI.Ajouter + "-list")]
        public async Task<IActionResult> Ajouter([FromBody] List<FractionTokenModel> models)
        {
            var result = await _sAjouter.Ajouter(models);
            return Ok(result);
        }

        [HttpPut(Helpers.ConstanteAPI.Modifier)]
        public async Task<IActionResult> Modifier([FromBody] FractionTokenModel model)
        {
            var result = await _sModifier.Modifier(model);
            return Ok(result);
        }

        [HttpPut(Helpers.ConstanteAPI.Modifier + "-list")]
        public async Task<IActionResult> Modifier([FromBody] List<FractionTokenModel> models)
        {
            var result = await _sModifier.Modifier(models);
            return Ok(result);
        }
    }
}