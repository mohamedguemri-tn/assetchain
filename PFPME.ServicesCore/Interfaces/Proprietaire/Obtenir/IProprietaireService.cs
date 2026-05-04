using PFPME.Models.Obtenir;

namespace PFPME.ServicesCore.Interfaces.Proprietaire.Obtenir
{
    public interface IProprietaireService
    {
        Task<ProprietaireModel> Obtenir(int id);
        Task<ProprietairePmeModel> ObtenirPme(int id);
        Task<ProprietaireGarantModel> ObtenirGarant(int id);
        Task<ProprietaireInvestisseurModel> ObtenirInvestisseur(int id);
        Task<List<ProprietaireModel>> ObtenirTous();
        Task<List<ProprietairePmeModel>> ObtenirPmes();
        Task<List<ProprietaireGarantModel>> ObtenirGarants();
        Task<List<ProprietaireInvestisseurModel>> ObtenirInvestisseurs();
        Task<ProprietaireModel> ObtenirParNom(string nomAbreger);
        Task<ProprietaireModel> ObtenirParNumFiscal(string numFiscal);
    }
}