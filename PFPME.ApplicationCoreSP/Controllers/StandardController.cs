using S = PFPME.ServicesCore.Interfaces.StandardToken.Supprimer;

namespace PFPME.ApplicationCoreSP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StandardController(S.IStandardTokenService sSupprimer) : ControllerBase
    {
        private readonly S.IStandardTokenService _sSupprimer = sSupprimer;

        [HttpDelete(Helpers.ConstanteAPI.Supprimer)]
        public async Task<IActionResult> Supprimer([FromBody] StandardTokenModel model)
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

        [HttpDelete(Helpers.ConstanteAPI.Supprimer + "-contrat/{idcontrat}")]
        public async Task<IActionResult> SupprimerParContrat(int idcontrat)
        {
            var result = await _sSupprimer.SupprimerParContrat(idcontrat);
            return Ok(result);
        }
    }
}