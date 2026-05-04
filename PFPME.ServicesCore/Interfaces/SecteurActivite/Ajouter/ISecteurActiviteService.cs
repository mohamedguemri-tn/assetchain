using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.SecteurActivite.Ajouter
{
    public interface ISecteurActiviteService
    {
        Task<DbResult> Ajouter(SecteurActiviteModel model);
    }
}