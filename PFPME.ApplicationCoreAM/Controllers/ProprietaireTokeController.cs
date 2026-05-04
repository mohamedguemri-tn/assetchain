using A = PFPME.ServicesCore.Interfaces.ProprietaireToken.Ajouter;
using M = PFPME.ServicesCore.Interfaces.ProprietaireToken.Modifier;

namespace PFPME.ApplicationCoreAM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProprietaireTokeController(
        A.IProprietaireTokenService sAjouter,
        M.IProprietaireTokenService sModifier) : ControllerBase
    {
        private readonly A.IProprietaireTokenService _sAjouter = sAjouter;
        private readonly M.IProprietaireTokenService _sModifier = sModifier;

        [HttpPost(Helpers.ConstanteAPI.Ajouter)]
        public async Task<IActionResult> Ajouter([FromBody] ProprietaireTokenModel model)
        {
            var result = await _sAjouter.Ajouter(model);
            return Ok(result);
        }

        [HttpPost(Helpers.ConstanteAPI.Ajouter + "-list")]
        public async Task<IActionResult> Ajouter([FromBody] List<ProprietaireTokenModel> models)
        {
            var result = await _sAjouter.Ajouter(models);
            return Ok(result);
        }

        [HttpPut(Helpers.ConstanteAPI.Modifier)]
        public async Task<IActionResult> Modifier([FromBody] ProprietaireTokenModel model)
        {
            var result = await _sModifier.Modifier(model);
            return Ok(result);
        }

        [HttpPut(Helpers.ConstanteAPI.Modifier + "-list")]
        public async Task<IActionResult> Modifier([FromBody] List<ProprietaireTokenModel> models)
        {
            var result = await _sModifier.Modifier(models);
            return Ok(result);
        }
    }
}