using A = PFPME.ServicesCore.Interfaces.SmartContract.Ajouter;
using M = PFPME.ServicesCore.Interfaces.SmartContract.Modifier;


namespace PFPME.ApplicationCoreAM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SmartContractController(
        A.ISmartContractService sAjouter,
        M.ISmartContractService sModifier) : ControllerBase
    {
        private readonly A.ISmartContractService _sAjouter = sAjouter;
        private readonly M.ISmartContractService _sModifier = sModifier;

        [HttpPost(Helpers.ConstanteAPI.Ajouter)]
        public async Task<IActionResult> Ajouter([FromBody] SmartContractModel model)
        {
            var result = await _sAjouter.Ajouter(model);
            return Ok(result);
        }

        [HttpPost(Helpers.ConstanteAPI.Ajouter + "-tous")]
        public async Task<IActionResult> AjouterTous([FromBody] SmartContractTousModel model)
        {
            var result = await _sAjouter.AjouterTous(model);
            return Ok(result);
        }

        [HttpPut(Helpers.ConstanteAPI.Modifier)]
        public async Task<IActionResult> Modifier([FromBody] SmartContractModel model)
        {
            var result = await _sModifier.Modifier(model);
            return Ok(result);
        }
    }
}