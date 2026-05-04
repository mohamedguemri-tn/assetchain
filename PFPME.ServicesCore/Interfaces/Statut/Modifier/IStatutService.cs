using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.Statut.Modifier
{
    public interface IStatutService
    {
        Task<DbResult> Modifier(StatutModel model);
    }
}