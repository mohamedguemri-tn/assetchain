using S = PFPME.ServicesCore.Interfaces.ParametreBlockchain.Supprimer;

namespace PFPME.ApplicationCoreSP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParametreController(S.IParmBlockchainService sSupprimer) : ControllerBase
    {
        private readonly S.IParmBlockchainService _sSupprimer = sSupprimer;

        [HttpDelete(Helpers.ConstanteAPI.Supprimer)]
        public async Task<IActionResult> Supprimer([FromBody] ParmBlockchainModel model)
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

        [HttpDelete(Helpers.ConstanteAPI.Supprimer + "-cle/{key}")]
        public async Task<IActionResult> Supprimer(string key)
        {
            var result = await _sSupprimer.Supprimer(key);
            return Ok(result);
        }
    }
}