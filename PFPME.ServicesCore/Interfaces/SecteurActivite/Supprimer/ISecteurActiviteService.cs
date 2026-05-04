using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.SecteurActivite.Supprimer
{
    public interface ISecteurActiviteService
    {
        Task<DbResult> Supprimer(SecteurActiviteModel model);
        Task<DbResult> Supprimer(int id);
    }
}