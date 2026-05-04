using PFPME.Models.Obtenir;

namespace PFPME.ServicesCore.Interfaces.TransactionActif.Obtenir
{
    public interface ITransactionActifService
    {
        Task<List<TransactionActifModel>> ObtenirTous();
        Task<List<TransactionActifModel>> ObtenirParActif(int idActif);
        Task<TransactionActifModel> Obtenir(int id);
    }
}