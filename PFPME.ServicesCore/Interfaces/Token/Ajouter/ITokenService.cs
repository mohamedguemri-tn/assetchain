using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.Token.Ajouter
{
    public interface ITokenService
    {
        Task<DbResult> Ajouter(TokenModel model);
    }
}