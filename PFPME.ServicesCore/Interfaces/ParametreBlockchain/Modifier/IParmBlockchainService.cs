using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.ParametreBlockchain.Modifier
{
    public interface IParmBlockchainService
    {
        Task<DbResult> Modifier(ParmBlockchainModel model);
    }
}