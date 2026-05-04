using O = PFPME.ServicesCore.Interfaces.Actif.Obtenir;

namespace PFPME.ApplicationCoreOB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActifController(O.IActifService sObtenir) : ControllerBase
    {
        private readonly O.IActifService _sObtenir = sObtenir;

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "/{id}")]
        public async Task<IActionResult> Obtenir(int id)
        {
            var result = await _sObtenir.Obtenir(id);
            if (result == null) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}", id);

            return Ok(result);
        }

        [HttpGet(Helpers.ConstanteAPI.ObtenirTous)]
        public async Task<IActionResult> ObtenirTous()
        {
            var result = await _sObtenir.ObtenirTous();
            if (result == null || result.Count == 0) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.ObtenirTous}");

            return Ok(result);
        }

        [HttpGet(Helpers.ConstanteAPI.ObtenirTous + "-garant/{idgarant}")]
        public async Task<IActionResult> ObtenirTousParGarant(int idgarant)
        {
            var result = await _sObtenir.ObtenirTousParGarant(idgarant);
            if (result == null || result.Count == 0) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.ObtenirTous}-garant", idgarant);

            return Ok(result);
        }

        [HttpGet(Helpers.ConstanteAPI.ObtenirTous + "-pme/{idpme}")]
        public async Task<IActionResult> ObtenirTousParPme(int idpme)
        {
            var result = await _sObtenir.ObtenirTousParPme(idpme);
            if (result == null || result.Count == 0) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.ObtenirTous}-pme", idpme);

            return Ok(result);
        }

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "-pme/{idpme}")]
        public async Task<IActionResult> ObtenirParPme(int idpme)
        {
            var result = await _sObtenir.ObtenirParPme(idpme);
            if (result == null || result.Count == 0) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}-pme", idpme);

            return Ok(result);
        }

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "-pme-garant/{idpme}")]
        public async Task<IActionResult> ObtenirParPmeAutreGarant(int idpme)
        {
            var result = await _sObtenir.ObtenirParPmeAutreGarant(idpme);
            if (result == null || result.Count == 0) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}-pme-garant", idpme);

            return Ok(result);
        }
    }
}