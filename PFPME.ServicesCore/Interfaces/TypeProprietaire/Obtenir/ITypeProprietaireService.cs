using PFPME.Models.Obtenir;

namespace PFPME.ServicesCore.Interfaces.TypeProprietaire.Obtenir
{
    public interface ITypeProprietaireService
    {
        Task<List<TypeProprietaireModel>> ObtenirTous();
        Task<TypeProprietaireModel> Obtenir(string code);
        Task<TypeProprietaireModel> Obtenir(int id);
    }
}