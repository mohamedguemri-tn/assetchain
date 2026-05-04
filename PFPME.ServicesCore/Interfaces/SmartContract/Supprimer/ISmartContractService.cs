using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.SmartContract.Supprimer
{
    public interface ISmartContractService
    {
        Task<DbResult> Supprimer(SmartContractModel model);
        Task<DbResult> Supprimer(int id);
    }
}