using PFPME.Models.Obtenir;

namespace PFPME.ServicesCore.Interfaces.ProprietaireToken.Obtenir
{
    public interface IProprietaireTokenService
    {
        Task<ProprietaireTokenModel> Obtenir(int id);
        Task<List<ProprietaireTokenModel>> ObtenirTous();
        Task<List<ProprietaireTokenModel>> ObtenirParToken(int idToken);
        Task<List<ProprietaireTokenModel>> ObtenirParFraction(int idFraction);
    }
}