using PFPME.Models.Obtenir;

namespace PFPME.ServicesCore.Interfaces.TypeActif.Obtenir
{
    public interface ITypeActifService
    {
        Task<List<TypeActifModel>> ObtenirTous();
        Task<List<TypeActifModel>> ObtenirParObjet(string objet);
        Task<TypeActifModel> Obtenir(string code);
        Task<TypeActifModel> Obtenir(int id);
    }
}