using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.FractionToken.Modifier
{
    public interface IFractionTokenService
    {
        Task<DbResult> Modifier(FractionTokenModel model);
        Task<DbResult> Modifier(List<FractionTokenModel> models);
    }
}