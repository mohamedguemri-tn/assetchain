using S = PFPME.ServicesCore.Interfaces.TypeProprietaire.Supprimer;

namespace PFPME.ApplicationCoreSP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TypeProprietaireController(S.ITypeProprietaireService sSupprimer) : ControllerBase
    {
        private readonly S.ITypeProprietaireService _sSupprimer = sSupprimer;

        [HttpDelete(Helpers.ConstanteAPI.Supprimer)]
        public async Task<IActionResult> Supprimer([FromBody] TypeProprietaireModel model)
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