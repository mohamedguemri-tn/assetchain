using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.StandardToken.Supprimer
{
    public interface IStandardTokenService
    {
        Task<DbResult> Supprimer(StandardTokenModel model);
        Task<DbResult> Supprimer(int id);
        Task<DbResult> SupprimerParContrat(int idContrat);
    }
}