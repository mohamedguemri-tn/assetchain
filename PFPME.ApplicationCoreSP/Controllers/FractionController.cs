using S = PFPME.ServicesCore.Interfaces.FractionToken.Supprimer;

namespace PFPME.ApplicationCoreSP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FractionController(S.IFractionTokenService sSupprimer) : ControllerBase
    {
        private readonly S.IFractionTokenService _sSupprimer = sSupprimer;

        [HttpDelete(Helpers.ConstanteAPI.Supprimer)]
        public async Task<IActionResult> Supprimer([FromBody] FractionTokenModel model)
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

        [HttpDelete(Helpers.ConstanteAPI.Supprimer + "-token/{idtoken}")]
        public async Task<IActionResult> SupprimerParToken(int idtoken)
        {
            var result = await _sSupprimer.SupprimerParToken(idtoken);
            return Ok(result);
        }
    }
}