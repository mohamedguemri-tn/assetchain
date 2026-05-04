using PFPME.Models.Obtenir;

namespace PFPME.ServicesCore.Interfaces.Statut.Obtenir
{
    public interface IStatutService
    {
        Task<List<StatutModel>> ObtenirTous();
        Task<List<StatutModel>> ObtenirParObjet(string objet);
        Task<StatutModel> Obtenir(string code);
    }
}