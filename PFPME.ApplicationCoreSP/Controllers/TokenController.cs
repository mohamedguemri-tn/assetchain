using S = PFPME.ServicesCore.Interfaces.Token.Supprimer;

namespace PFPME.ApplicationCoreSP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController(S.ITokenService sSupprimer) : ControllerBase
    {
        private readonly S.ITokenService _sSupprimer = sSupprimer;

        [HttpDelete(Helpers.ConstanteAPI.Supprimer)]
        public async Task<IActionResult> Supprimer([FromBody] TokenModel model)
        {
            var result = await _sSupprimer.Supprimer(model);
            return Ok(result);
        }

        [HttpDelete(Helpers.ConstanteAPI.Supprimer + "/{id}")]
        public async Task<IActionResult> Supprimer(int id)
        {
            var result = await _sSupprimer.Supprimer(id);
            return Ok(result);
        }
    }
}