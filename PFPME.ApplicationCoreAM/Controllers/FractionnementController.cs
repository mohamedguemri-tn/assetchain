using PFPME.ApplicationCoreAM.Shared;
using A = PFPME.ServicesCore.Interfaces.Fractionnement.Ajouter;
using M = PFPME.ServicesCore.Interfaces.Fractionnement.Modifier;

namespace PFPME.ApplicationCoreAM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FractionnementController(
        A.IFractionnementTokenService sAjouter,
        M.IFractionnementTokenService sModifier) : ControllerBase
    {
        private readonly A.IFractionnementTokenService _sAjouter = sAjouter;
        private readonly M.IFractionnementTokenService _sModifier = sModifier;

        [HttpPost(Helpers.ConstanteAPI.Ajouter)]
        public async Task<IActionResult> Ajouter([FromBody] FractionnementTokenModel model)
        {
            var result = await _sAjouter.Ajouter(model);
            return Ok(result);
        }

        [HttpPut(Helpers.ConstanteAPI.Modifier)]
        public Task<IActionResult> Modifier([FromBody] FractionnementTokenModel model)
        {
            return Task.FromResult(Result.NotImplemented($"{this.GetType().Name}.{Helpers.ConstanteAPI.Modifier}"));
        }
    }
}