using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.Actif.Ajouter
{
    public interface IActifService
    {
        Task<DbResult> Ajouter(ActifModel model);
    }
}