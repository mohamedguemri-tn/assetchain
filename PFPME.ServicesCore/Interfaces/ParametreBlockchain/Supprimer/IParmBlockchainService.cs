using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.ParametreBlockchain.Supprimer
{
    public interface IParmBlockchainService
    {
        Task<DbResult> Supprimer(ParmBlockchainModel model);
        Task<DbResult> Supprimer(string key);
        Task<DbResult> Supprimer(int id);
    }
}