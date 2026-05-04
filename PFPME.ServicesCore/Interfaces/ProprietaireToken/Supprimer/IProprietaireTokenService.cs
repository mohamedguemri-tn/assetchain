using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.ProprietaireToken.Supprimer
{
    public interface IProprietaireTokenService
    {
        Task<DbResult> Supprimer(ProprietaireTokenModel model);
        Task<DbResult> Supprimer(int id);
        Task<DbResult> SupprimerParToken(int idToken);
        Task<DbResult> SupprimerParFraction(int idFraction);
    }
}