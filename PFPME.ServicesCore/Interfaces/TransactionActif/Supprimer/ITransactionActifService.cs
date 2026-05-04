using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.TransactionActif.Supprimer
{
    public interface ITransactionActifService
    {
        Task<DbResult> Supprimer(TransactionActifModel model);
        Task<DbResult> Supprimer(int id);
    }
}