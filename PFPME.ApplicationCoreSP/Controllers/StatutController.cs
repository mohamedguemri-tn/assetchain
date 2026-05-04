using S = PFPME.ServicesCore.Interfaces.Statut.Supprimer;

namespace PFPME.ApplicationCoreSP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatutController(S.IStatutService sSupprimer) : ControllerBase
    {
        private readonly S.IStatutService _sSupprimer = sSupprimer;

        [HttpDelete(Helpers.ConstanteAPI.Supprimer)]
        public async Task<IActionResult> Supprimer([FromBody] StatutModel model)
        {
            var result = await _sSupprimer.Supprimer(model);
            return Ok(result);
        }

        [HttpDelete(Helpers.ConstanteAPI.Supprimer + "/{code}")]
        public async Task<IActionResult> Supprimer(string code)
        {
            var result = await _sSupprimer.Supprimer(code);
            return Ok(result);
        }
    }
}