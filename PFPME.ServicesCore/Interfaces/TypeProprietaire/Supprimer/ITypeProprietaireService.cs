using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.TypeProprietaire.Supprimer
{
    public interface ITypeProprietaireService
    {
        Task<DbResult> Supprimer(TypeProprietaireModel model);
        Task<DbResult> Supprimer(int id);
    }
}