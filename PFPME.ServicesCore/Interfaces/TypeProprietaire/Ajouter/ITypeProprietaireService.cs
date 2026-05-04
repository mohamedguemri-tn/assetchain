using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.TypeProprietaire.Ajouter
{
    public interface ITypeProprietaireService
    {
        Task<DbResult> Ajouter(TypeProprietaireModel model);
    }
}