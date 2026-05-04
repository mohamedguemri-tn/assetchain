using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Models.Obtenir;

namespace PFPME.ServicesCore.Interfaces.Proprietaire.Supprimer
{
    public interface IProprietaireService
    {
        Task<DbResult> Supprimer(PFPME.Models.Envoyer.ProprietaireModel model);
        Task<DbResult> SupprimerObtenir(PFPME.Models.Obtenir.ProprietaireModel model);
        Task<DbResult> Supprimer(int id);
        Task<DbResult> SupprimerId(int id);
    }
}