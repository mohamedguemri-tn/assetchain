using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.TransactionActif.Ajouter
{
    public interface ITransactionActifService
    {
        Task<DbResult> Ajouter(TransactionActifModel model);
    }
}