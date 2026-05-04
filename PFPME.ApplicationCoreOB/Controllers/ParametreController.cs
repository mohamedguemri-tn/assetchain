using O = PFPME.ServicesCore.Interfaces.ParametreBlockchain.Obtenir;

namespace PFPME.ApplicationCoreOB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParametreController(O.IParmBlockchainService sObtenir) : ControllerBase
    {
        private readonly O.IParmBlockchainService _sObtenir = sObtenir;

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "/{id}")]
        public async Task<IActionResult> Obtenir(int id)
        {
            var result = await _sObtenir.Obtenir(id);
            if (result == null) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}", id);

            return Ok(result);
        }

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "-cle/{key}")]
        public async Task<IActionResult> Obtenir(string key)
        {
            var result = await _sObtenir.Obtenir(key);
            if (result == null) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}-cle", key);

            return Ok(result);
        }

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "-objet/{objet}")]
        public async Task<IActionResult> ObtenirParObjet(string objet)
        {
            var result = await _sObtenir.ObtenirParObjet(objet);
            if (result == null || result.Count == 0) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}-objet", objet);

            return Ok(result);
        }

        [HttpGet(Helpers.ConstanteAPI.ObtenirTous)]
        public async Task<IActionResult> ObtenirTous()
        {
            var result = await _sObtenir.ObtenirTous();
            if (result == null || result.Count == 0) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.ObtenirTous}");

            return Ok(result);
        }
    }
}