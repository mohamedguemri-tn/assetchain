using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.TypeProprietaire.Modifier
{
    public interface ITypeProprietaireService
    {
        Task<DbResult> Modifier(TypeProprietaireModel model);
    }
}