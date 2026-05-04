using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.SecteurActivite.Modifier
{
    public interface ISecteurActiviteService
    {
        Task<DbResult> Modifier(SecteurActiviteModel model);
    }
}