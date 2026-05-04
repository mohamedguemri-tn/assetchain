using A = PFPME.ServicesCore.Interfaces.Actif.Ajouter;
using M = PFPME.ServicesCore.Interfaces.Actif.Modifier;

namespace PFPME.ApplicationCoreAM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActifController(
        A.IActifService sAjouter,
        M.IActifService sModifier) : ControllerBase
    {
        private readonly A.IActifService _sAjouter = sAjouter;
        private readonly M.IActifService _sModifier = sModifier;

        [HttpPost(Helpers.ConstanteAPI.Ajouter)]
        public async Task<IActionResult> Ajouter([FromBody] ActifModel model)
        {
            var result = await _sAjouter.Ajouter(model);
            return Ok(result);
        }


        

        [HttpPut("modifier")]
        public async Task<IActionResult> Modifier([FromBody] ActifModel model)
        {
            var result = await _sModifier.Modifier(model);
            return Ok(result);

        }

        [HttpPut(Helpers.ConstanteAPI.Modifier + "-list")]
        public async Task<IActionResult> Modifier([FromBody] List<ActifModel> models)
        {
            var result = await _sModifier.Modifier(models);
            return Ok(result);
        }
    }
}