using PFPME.Models.Obtenir;

namespace PFPME.ServicesCore.Interfaces.StandardToken.Obtenir
{
    public interface IStandardTokenService
    {
        Task<List<StandardTokenModel>> ObtenirTous();
        Task<StandardTokenModel> Obtenir(int id);
        Task<List<StandardTokenModel>> ObtenirParContrat(int idContrat);
    }
}