using PFPME.Models.Obtenir;

namespace PFPME.ServicesCore.Interfaces.FractionToken.Obtenir
{
    public interface IFractionTokenService
    {
        Task<FractionTokenModel> Obtenir(int id);
        Task<List<FractionTokenModel>> ObtenirTous();
        Task<List<FractionTokenModel>> ObtenirParToken(int idToken);
    }
}