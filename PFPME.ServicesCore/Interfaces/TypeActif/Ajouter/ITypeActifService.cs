using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.TypeActif.Ajouter
{
    public interface ITypeActifService
    {
        Task<DbResult> Ajouter(TypeActifModel model);
    }
}