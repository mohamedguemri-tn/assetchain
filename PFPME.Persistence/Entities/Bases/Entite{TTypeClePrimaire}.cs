using PFPME.Persistence.Interfaces;

namespace PFPME.Persistence.Entities.Bases
{
    /// <summary>
    /// Classe qui représente la classe de base pour une entité avec une clé primaire autre qu'un nombre (int).
    /// </summary>
    /// <typeparam name="TTypeClePrimaire">Paramètre générique qui représente le type de la clé primaire.</typeparam>
    public abstract class Entite<TTypeClePrimaire> : IEntite<TTypeClePrimaire>
    {
        /// <summary>
        /// Obtient ou définit la clé primaire de l'entité.
        /// </summary>
        //[NotMapped]
        public virtual TTypeClePrimaire Id { get; set; }
    }
}