using PFPME.Models.Obtenir;

namespace PFPME.ServicesCore.Interfaces.Fractionnement.Obtenir
{
    public interface IFractionnementTokenService
    {
        Task<FractionnementTokenModel> Obtenir(int id);
        Task<List<FractionnementTokenModel>> ObtenirTous();
        Task<List<FractionnementTokenModel>> ObtenirParToken(int idToken);
    }
}