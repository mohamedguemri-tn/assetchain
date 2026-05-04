using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.FractionToken.Supprimer
{
    public interface IFractionTokenService
    {
        Task<DbResult> Supprimer(FractionTokenModel model);
        Task<DbResult> Supprimer(int id);
        Task<DbResult> SupprimerParToken(int idToken);
    }
}