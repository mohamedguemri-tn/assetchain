using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.Proprietaire.Modifier
{
    public interface IProprietaireService
    {
        Task<DbResult> Modifier(ProprietaireModel model);
        Task<DbResult> ModifierObtenir(PFPME.Models.Obtenir.ProprietaireModel model);
    }
}