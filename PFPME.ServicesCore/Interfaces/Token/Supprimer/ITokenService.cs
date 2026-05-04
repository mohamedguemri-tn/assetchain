using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.Token.Supprimer
{
    public interface ITokenService
    {
        Task<DbResult> Supprimer(TokenModel model);
        Task<DbResult> Supprimer(int id);
    }
}