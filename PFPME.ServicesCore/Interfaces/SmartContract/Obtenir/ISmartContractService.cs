using PFPME.Models.Obtenir;

namespace PFPME.ServicesCore.Interfaces.SmartContract.Obtenir
{
    public interface ISmartContractService
    {
        Task<List<SmartContractModel>> ObtenirTous();
        Task<SmartContractModel> Obtenir(int id);
        Task<SmartContractModel?> ObtenirParActif(int idActif);
        Task<List<SmartContractModel>?> ObtenirParPme(int idPme);
    }
}