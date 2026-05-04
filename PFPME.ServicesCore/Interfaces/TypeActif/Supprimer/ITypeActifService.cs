using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.TypeActif.Supprimer
{
    public interface ITypeActifService
    {
        Task<DbResult> Supprimer(TypeActifModel model);
        Task<DbResult> Supprimer(string code);
        Task<DbResult> Supprimer(int id);
    }
}