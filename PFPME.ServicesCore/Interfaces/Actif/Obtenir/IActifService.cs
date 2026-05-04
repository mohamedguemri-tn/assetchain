using PFPME.Models.Obtenir;

namespace PFPME.ServicesCore.Interfaces.Actif.Obtenir
{
    public interface IActifService
    {
        /// <summary>
        /// Obtenir un actif avec l'Id
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>Actif</returns>
        Task<ActifModel> Obtenir(int id);

        /// <summary>
        /// Obtenir la liste des actifs
        /// </summary>
        /// <returns>Liste Actif</returns>
        Task<List<ActifModel>> ObtenirTous();

        /// <summary>
        /// Obtenir la liste des actifs par un garant
        /// </summary>
        /// <param name="idGarant">Id Garant</param>
        /// <returns>Liste Actif</returns>
        Task<List<ActifModel>> ObtenirTousParGarant(int idGarant);

        /// <summary>
        /// Obtenir la liste des actifs par un pme
        /// </summary>
        /// <param name="idPme">Id Pme</param>
        /// <returns>Liste Actif</returns>
        Task<List<ActifModel>> ObtenirTousParPme(int idPme);

        /// <summary>
        /// Obtenir la liste des actifs par un pme
        /// </summary>
        /// <param name="idPme">Id Pme</param>
        /// <returns>Liste Actif</returns>
        Task<List<ActifModel>> ObtenirParPme(int idPme);

        /// <summary>
        /// Obtenir la liste des actifs des autres garnats par un pme 
        /// </summary>
        /// <param name="idPme">Id Pme</param>
        /// <returns>Liste Actif</returns>
        Task<List<ActifModel>> ObtenirParPmeAutreGarant(int idPme);
    }
}