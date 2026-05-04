using S = PFPME.ServicesCore.Interfaces.TypeActif.Supprimer;

namespace PFPME.ApplicationCoreSP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TypeActifController(S.ITypeActifService sSupprimer) : ControllerBase
    {
        private readonly S.ITypeActifService _sSupprimer = sSupprimer;

        [HttpDelete(Helpers.ConstanteAPI.Supprimer)]
        public async Task<IActionResult> Supprimer([FromBody] TypeActifModel model)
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

        [HttpDelete(Helpers.ConstanteAPI.Supprimer + "-code/{code}")]
        public async Task<IActionResult> Supprimer(string code)
        {
            var result = await _sSupprimer.Supprimer(code);
            return Ok(result);
        }
    }
}