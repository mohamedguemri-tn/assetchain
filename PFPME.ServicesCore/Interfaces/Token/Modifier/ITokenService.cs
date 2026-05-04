using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.Token.Modifier
{
    public interface ITokenService
    {
        Task<DbResult> Modifier(TokenModel model);
    }
}