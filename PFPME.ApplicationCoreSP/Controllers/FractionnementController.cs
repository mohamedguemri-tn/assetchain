using PFPME.ApplicationCoreSP.Shared;
using S = PFPME.ServicesCore.Interfaces.Fractionnement.Supprimer;

namespace PFPME.ApplicationCoreSP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FractionnementController(S.IFractionnementTokenService sSupprimer) : ControllerBase
    {
        private readonly S.IFractionnementTokenService _sSupprimer = sSupprimer;

        [HttpDelete(Helpers.ConstanteAPI.Supprimer)]
        public Task<IActionResult> Supprimer([FromBody] FractionnementTokenModel model)
        {
            return Task.FromResult(Result.NotImplemented($"{this.GetType().Name}.{Helpers.ConstanteAPI.Supprimer}"));
        }
    }
}