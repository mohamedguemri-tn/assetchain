using S = PFPME.ServicesCore.Interfaces.ProprietaireToken.Supprimer;

namespace PFPME.ApplicationCoreSP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProprietaireTokeController(S.IProprietaireTokenService sSupprimer) : ControllerBase
    {
        private readonly S.IProprietaireTokenService _sSupprimer = sSupprimer;

        [HttpDelete(Helpers.ConstanteAPI.Supprimer)]
        public async Task<IActionResult> Supprimer([FromBody] ProprietaireTokenModel model)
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

        [HttpDelete(Helpers.ConstanteAPI.Supprimer + "-fraction/{idfraction}")]
        public async Task<IActionResult> SupprimerParFraction(int idfraction)
        {
            var result = await _sSupprimer.SupprimerParFraction(idfraction);
            return Ok(result);
        }
    }
}