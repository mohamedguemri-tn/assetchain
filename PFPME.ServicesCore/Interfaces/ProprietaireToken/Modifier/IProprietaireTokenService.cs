using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.ProprietaireToken.Modifier
{
    public interface IProprietaireTokenService
    {
        Task<DbResult> Modifier(ProprietaireTokenModel model);
        Task<DbResult> Modifier(List<ProprietaireTokenModel> models);
    }
}