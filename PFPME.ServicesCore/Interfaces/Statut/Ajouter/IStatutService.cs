using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.Statut.Ajouter
{
    public interface IStatutService
    {
        Task<DbResult> Ajouter(StatutModel model);
    }
}