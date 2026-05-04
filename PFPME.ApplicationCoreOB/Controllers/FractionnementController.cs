using O = PFPME.ServicesCore.Interfaces.Fractionnement.Obtenir;

namespace PFPME.ApplicationCoreOB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FractionnementController(O.IFractionnementTokenService sObtenir) : ControllerBase
    {
        private readonly O.IFractionnementTokenService _sObtenir = sObtenir;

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

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "-token/{idtoken}")]
        public async Task<IActionResult> ObtenirParToken(int idtoken)
        {
            var result = await _sObtenir.ObtenirParToken(idtoken);
            if (result == null || result.Count == 0) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}-token", idtoken);

            return Ok(result);
        }
    }
}