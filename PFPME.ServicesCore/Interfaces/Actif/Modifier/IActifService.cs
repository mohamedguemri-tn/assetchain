using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.Actif.Modifier
{
    public interface IActifService
    {
        Task<DbResult> Modifier(ActifModel model);
        Task<DbResult> Modifier(List<ActifModel> models);
    }
}