using A = PFPME.ServicesCore.Interfaces.TransactionActif.Ajouter;
using M = PFPME.ServicesCore.Interfaces.TransactionActif.Modifier;

namespace PFPME.ApplicationCoreAM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionActifController(
        A.ITransactionActifService sAjouter,
        M.ITransactionActifService sModifier) : ControllerBase
    {
        private readonly A.ITransactionActifService _sAjouter = sAjouter;
        private readonly M.ITransactionActifService _sModifier = sModifier;

        [HttpPost(Helpers.ConstanteAPI.Ajouter)]
        public async Task<IActionResult> Ajouter([FromBody] TransactionActifModel model)
        {
            var result = await _sAjouter.Ajouter(model);
            return Ok(result);
        }

        [HttpPut(Helpers.ConstanteAPI.Modifier)]
        public async Task<IActionResult> Modifier([FromBody] TransactionActifModel model)
        {
            var result = await _sModifier.Modifier(model);
            return Ok(result);
        }
    }
}