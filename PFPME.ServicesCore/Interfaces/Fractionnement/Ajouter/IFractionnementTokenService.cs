using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.Fractionnement.Ajouter
{
    public interface IFractionnementTokenService
    {
        Task<DbResult> Ajouter(FractionnementTokenModel model);
    }
}