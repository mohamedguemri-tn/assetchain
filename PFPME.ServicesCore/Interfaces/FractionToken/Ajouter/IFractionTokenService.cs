using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.FractionToken.Ajouter
{
    public interface IFractionTokenService
    {
        Task<DbResult> Ajouter(FractionTokenModel model);
        Task<DbResult> Ajouter(List<FractionTokenModel> models);
    }
}