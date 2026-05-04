using PFPME.Helpers;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.SmartContract.Ajouter
{
    public interface ISmartContractService
    {
        Task<DbResult> Ajouter(SmartContractModel model);
        Task<SaveDbResult> AjouterTous(SmartContractTousModel model);
    }
}