using O = PFPME.ServicesCore.Interfaces.SmartContract.Obtenir;

namespace PFPME.ApplicationCoreOB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SmartContractController(O.ISmartContractService sObtenir) : ControllerBase
    {
        private readonly O.ISmartContractService _sObtenir = sObtenir;

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "/{id}")]
        public async Task<IActionResult> Obtenir(int id)
        {
            var result = await _sObtenir.Obtenir(id);
            if (result == null) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}", id);

            return Ok(result);
        }

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "-actif/{idactif}")]
        public async Task<IActionResult> ObtenirParActif(int idactif)
        {
            var result = await _sObtenir.ObtenirParActif(idactif);
            if (result == null) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}-actif", idactif);

            return Ok(result);
        }

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "-pme/{idpme}")]
        public async Task<IActionResult> ObtenirParPme(int idpme)
        {
            var result = await _sObtenir.ObtenirParPme(idpme);
            if (result == null || result.Count == 0) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}-pme", idpme);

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