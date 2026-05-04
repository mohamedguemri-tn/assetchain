using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.TransactionActif.Modifier
{
    public interface ITransactionActifService
    {
        Task<DbResult> Modifier(TransactionActifModel model);
    }
}