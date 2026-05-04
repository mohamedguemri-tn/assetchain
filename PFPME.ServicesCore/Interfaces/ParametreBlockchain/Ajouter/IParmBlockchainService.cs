using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.ParametreBlockchain.Ajouter
{
    public interface IParmBlockchainService
    {
        Task<DbResult> Ajouter(ParmBlockchainModel model);
    }
}