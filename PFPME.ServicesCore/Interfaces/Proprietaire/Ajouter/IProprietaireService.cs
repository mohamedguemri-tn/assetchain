using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using System.Data;

namespace PFPME.ServicesCore.Interfaces.Proprietaire.Ajouter
{
    public interface IProprietaireService
    {
        Task<int?> Ajouter(ProprietaireModel model);
        Task<int?> ajouterMembreAsync(int pmeId, PFPmeUser user);
        
    }
}