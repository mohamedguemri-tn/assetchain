using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.Actif.Supprimer
{
    public interface IActifService
    {
        Task<DbResult> Supprimer(ActifModel model);
        Task<DbResult> Supprimer(int id);
        Task<DbResult> SupprimerParPme(int idPme);
        Task<DbResult> SupprimerParGarant(int idGarant);
    }
}