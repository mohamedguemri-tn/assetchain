using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.Statut.Supprimer
{
    public interface IStatutService
    {
        Task<DbResult> Supprimer(StatutModel model);
        Task<DbResult> Supprimer(string code);
    }
}