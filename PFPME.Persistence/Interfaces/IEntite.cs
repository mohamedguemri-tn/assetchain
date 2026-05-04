namespace PFPME.Persistence.Interfaces
{
    /// <summary>
    /// Interface qui représente une entité avec une clé primaire de type générique.
    /// </summary>
    /// <typeparam name="T">Type de la clé primaire.</typeparam>
    public interface IEntite<T> : IEntite
    {
        /// <summary>
        /// Obtient ou définit la clé primaire de l'entité.
        /// </summary>
        T Id { get; set; }
    }

    /// <summary>
    /// Interface qui sert seulement à faire du ciblage.
    /// </summary>
    public interface IEntite
    {
    }
}