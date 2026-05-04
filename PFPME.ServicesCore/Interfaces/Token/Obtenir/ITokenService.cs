using PFPME.Models.Obtenir;

namespace PFPME.ServicesCore.Interfaces.Token.Obtenir
{
    public interface ITokenService
    {
        Task<List<TokenModel>> ObtenirTous();
        Task<TokenModel> Obtenir(int id);
    }
}