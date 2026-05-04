using A = PFPME.ServicesCore.Interfaces.Token.Ajouter;
using M = PFPME.ServicesCore.Interfaces.Token.Modifier;

namespace PFPME.ApplicationCoreAM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController(
        A.ITokenService sAjouter,
        M.ITokenService sModifier) : ControllerBase
    {
        private readonly A.ITokenService _sAjouter = sAjouter;
        private readonly M.ITokenService _sModifier = sModifier;

        [HttpPost(Helpers.ConstanteAPI.Ajouter)]
        public async Task<IActionResult> Ajouter([FromBody] TokenModel model)
        {
            var result = await _sAjouter.Ajouter(model);
            return Ok(result);
        }

        [HttpPut(Helpers.ConstanteAPI.Modifier)]
        public async Task<IActionResult> Modifier([FromBody] TokenModel model)
        {
            var result = await _sModifier.Modifier(model);
            return Ok(result);
        }
    }
}