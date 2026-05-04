using O = PFPME.ServicesCore.Interfaces.SecteurActivite.Obtenir;

namespace PFPME.ApplicationCoreOB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SecteurActiviteController(O.ISecteurActiviteService sObtenir) : ControllerBase
    {
        private readonly O.ISecteurActiviteService _sObtenir = sObtenir;

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "/{id}")]
        public async Task<IActionResult> Obtenir(int id)
        {
            var result = await _sObtenir.Obtenir(id);
            if (result == null) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}", id);

            return Ok(result);
        }

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "-code/{code}")]
        public async Task<IActionResult> Obtenir(string code)
        {
            var result = await _sObtenir.Obtenir(code);
            if (result == null) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}-code", code);

            return Ok(result);
        }

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "-actif")]
        public async Task<IActionResult> Obtenir([FromQuery] bool actif)
        {
            var result = await _sObtenir.Obtenir(actif);
            if (result == null || result.Count == 0) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}-actif");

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