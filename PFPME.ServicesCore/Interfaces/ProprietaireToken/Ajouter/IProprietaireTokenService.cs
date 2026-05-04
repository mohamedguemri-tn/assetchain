using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.ProprietaireToken.Ajouter
{
    public interface IProprietaireTokenService
    {
        Task<DbResult> Ajouter(ProprietaireTokenModel model);
        Task<DbResult> Ajouter(List<ProprietaireTokenModel> models);
    }
}