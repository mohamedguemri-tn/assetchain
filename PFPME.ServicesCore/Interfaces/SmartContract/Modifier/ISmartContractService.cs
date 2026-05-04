using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.SmartContract.Modifier
{
    public interface ISmartContractService
    {
        Task<DbResult> Modifier(SmartContractModel model);
    }
}