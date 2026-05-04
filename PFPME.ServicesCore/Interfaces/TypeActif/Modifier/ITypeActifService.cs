using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.TypeActif.Modifier
{
    public interface ITypeActifService
    {
        Task<DbResult> Modifier(TypeActifModel model);
    }
}