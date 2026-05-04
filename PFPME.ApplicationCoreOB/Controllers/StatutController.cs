using O = PFPME.ServicesCore.Interfaces.Statut.Obtenir;

namespace PFPME.ApplicationCoreOB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatutController(O.IStatutService sObtenir) : ControllerBase
    {
        private readonly O.IStatutService _sObtenir = sObtenir;

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "/{code}")]
        public async Task<IActionResult> Obtenir(string code)
        {
            var result = await _sObtenir.Obtenir(code);
            if (result == null) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}", code);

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