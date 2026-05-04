using S = PFPME.ServicesCore.Interfaces.SmartContract.Supprimer;


namespace PFPME.ApplicationCoreSP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SmartContractController(S.ISmartContractService sSupprimer) : ControllerBase
    {
        private readonly S.ISmartContractService _sSupprimer = sSupprimer;

        [HttpDelete(Helpers.ConstanteAPI.Supprimer)]
        public async Task<IActionResult> Supprimer([FromBody] SmartContractModel model)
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