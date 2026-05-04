using PFPME.Models.Obtenir;

namespace PFPME.ServicesCore.Interfaces.ParametreBlockchain.Obtenir
{
    public interface IParmBlockchainService
    {
        Task<List<ParmBlockchainModel>> ObtenirTous();
        Task<List<ParmBlockchainModel>> ObtenirParObjet(string objet);
        Task<ParmBlockchainModel> Obtenir(string key);
        Task<ParmBlockchainModel> Obtenir(int id);
    }
}