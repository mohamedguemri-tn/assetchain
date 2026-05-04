using S = PFPME.ServicesCore.Interfaces.Actif.Supprimer;

namespace PFPME.ApplicationCoreSP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActifController(S.IActifService sSupprimer) : ControllerBase
    {
        private readonly S.IActifService _sSupprimer = sSupprimer;

        [HttpDelete(Helpers.ConstanteAPI.Supprimer)]
        public async Task<IActionResult> Supprimer([FromBody] ActifModel model)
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

        [HttpDelete(Helpers.ConstanteAPI.Supprimer + "-pme/{idpme}")]
        public async Task<IActionResult> SupprimerParPme(int idpme)
        {
            var result = await _sSupprimer.SupprimerParPme(idpme);
            return Ok(result);
        }

        [HttpDelete(Helpers.ConstanteAPI.Supprimer + "-garant/{idgarant}")]
        public async Task<IActionResult> SupprimerParGarant(int idgarant)
        {
            var result = await _sSupprimer.SupprimerParGarant(idgarant);
            return Ok(result);
        }
    }
}