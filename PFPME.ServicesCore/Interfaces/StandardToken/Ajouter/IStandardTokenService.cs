using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.StandardToken.Ajouter
{
    public interface IStandardTokenService
    {
        Task<DbResult> Ajouter(StandardTokenModel model);
        Task<DbResult> Ajouter(List<StandardTokenModel> models);
    }
}