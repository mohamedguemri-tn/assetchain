using PFPME.Models.Obtenir;

namespace PFPME.ServicesCore.Interfaces.SecteurActivite.Obtenir
{
    public interface ISecteurActiviteService
    {
        Task<List<SecteurActiviteModel>> ObtenirTous();
        Task<List<SecteurActiviteModel>> Obtenir(bool actif);
        Task<SecteurActiviteModel> Obtenir(int id);
        Task<SecteurActiviteModel> Obtenir(string code);
    }
}