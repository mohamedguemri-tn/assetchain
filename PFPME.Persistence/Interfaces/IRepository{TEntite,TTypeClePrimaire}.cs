using PFPME.Persistence.Entities;
using System.Linq.Expressions;

namespace PFPME.Persistence.Interfaces
{
    /// <summary>
    /// Interface qui représente la base du Repository Pattern pour les entités.
    /// </summary>
    /// <typeparam name="TEntite">Paramètre générique qui représente l'entité qui doit implémenter <see cref="IEntite{T}"/>.</typeparam>
    /// <typeparam name="TTypeClePrimaire">Paramètre générique qui représente le type de la clé primaire.</typeparam>
    public interface IRepository<TEntite, TTypeClePrimaire>
      where TEntite : IEntite<TTypeClePrimaire>
    {
        /// <summary>
        /// Méthode qui permet d'obtenir une entité par son Id.
        /// </summary>
        /// <param name="id">Paramètre qui représente le Id de l'entité recherchée.</param>
        /// <param name="includes">Les entités de navigation à inclure.</param>
        /// <returns>L'entité si elle existe, sinon null.</returns>
        Task<TEntite> GetByIdAsync(TTypeClePrimaire id, params Expression<Func<TEntite, object>>[] includes);

        /// <summary>
        /// Méthode qui permet d'obtenir la première entité.
        /// </summary>
        /// <returns>La première entité, sinon null si aucune entité.</returns>
        Task<TEntite> FirstOrDefaultAsync();

        /// <summary>
        /// Méthode qui permet d'obtenir la première entité qui respecte une expression.
        /// </summary>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <param name="includes">Les entités de navigation à inclure.</param>
        /// <returns>La première entité qui respecte l'expression, sinon null si aucune entité ne respecte l'expression.</returns>
        Task<TEntite> FirstOrDefaultAsync(Expression<Func<TEntite, bool>> expression, params Expression<Func<TEntite, object>>[] includes);

        /// <summary>
        /// Méthode qui permet d'obtenir la dernière entité.
        /// </summary>
        /// <returns>La dernière entité, sinon null si aucune entité.</returns>
        Task<TEntite> LastOrDefaultAsync();

        /// <summary>
        /// Méthode qui permet d'obtenir la dernière entité qui respecte une expression.
        /// </summary>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <param name="includes">Les entités de navigation à inclure.</param>
        /// <returns>La dernière entité qui respecte l'expression, sinon null si aucune entité ne respecte l'expression.</returns>
        Task<TEntite> LastOrDefaultAsync(Expression<Func<TEntite, bool>> expression, params Expression<Func<TEntite, object>>[] includes);

        /// <summary>
        /// Méthode qui permet d'obtenir le nombre d'entités.
        /// </summary>
        /// <returns>Le nombre d'entités existantes dans la table.</returns>
        Task<int> CountAsync();

        /// <summary>
        /// Méthode qui permet d'obtenir le nombre d'entités qui respectent une expression.
        /// </summary>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <returns>Le nombre d'entités dans la table qui respectent l'expression en paramètre.</returns>
        Task<int> CountAsync(Expression<Func<TEntite, bool>> expression);

        /// <summary>
        /// Méthode qui permet de savoir si une entité existe selon l'expression.
        /// </summary>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <returns>Vrai si au moins une entité respecte l'expression, sinon retourne faux.</returns>
        Task<bool> ExistAsync(Expression<Func<TEntite, bool>> expression);

        /// <summary>
        /// Méthode qui permet d'obtenir la liste des entités.
        /// </summary>
        /// <param name="includes">Paramètre qui permet d'extraire les elements de navigation.</param>
        /// <returns>La liste des entités.</returns>
        Task<List<TEntite>> ToListAsync(params Expression<Func<TEntite, object>>[] includes);

        /// <summary>
        /// Méthode qui permet d'obtenir la liste des entités qui respectent une expression.
        /// </summary>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <param name="includes">Paramètre qui permet d'extraire les elements de navigation.</param>
        /// <returns>Une liste des entités qui respectent l'expression.</returns>
        Task<List<TEntite>> ToListAsync(Expression<Func<TEntite, bool>> expression, params Expression<Func<TEntite, object>>[] includes);

        /// <summary>
        /// Méthode qui permet d'obtenir une liste projetée d'entités en fonction d'une condition.
        /// </summary>
        /// <typeparam name="TProjection">Le type de la projection.</typeparam>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <param name="projection">Paramètre qui représente la projection des données.</param>
        /// <param name="includes">Paramètre qui permet d'extraire les elements de navigation.</param>
        /// <returns>Une liste des données projetées.</returns>
        Task<List<TProjection>> ToListProjectedAsync<TProjection>(Expression<Func<TEntite, bool>> expression, Expression<Func<TEntite, TProjection>> projection, params Expression<Func<TEntite, object>>[] includes);

        /// <summary>
        /// Méthode qui permet d'obtenir le top X de la liste des entités qui respectent une expression.
        /// </summary>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <param name="maxElements">Paramètre qui représente le top X de la liste des entités.</param>
        /// <param name="includes">Paramètre qui permet d'extraire les elements de navigation.</param>
        /// <returns>Une liste des entités qui respectent l'expression.</returns>
        Task<List<TEntite>> ToTopListAsync(Expression<Func<TEntite, bool>> expression, int maxElements, params Expression<Func<TEntite, object>>[] includes);

        /// <summary>
        /// Méthode qui permet d'obtenir la liste des entités avec tri asc.
        /// </summary>
        /// <param name="orderBy">Paramètre de tri asc</param>
        /// <param name="includes">Paramètre qui permet d'extraire les elements de navigation.</param>
        /// <returns>La liste des entités.</returns>
        Task<List<TEntite>> ToListOrderByAsync(Expression<Func<TEntite, object>> orderBy, params Expression<Func<TEntite, object>>[] includes);

        /// <summary>
        /// Méthode qui permet d'obtenir la liste des entités avec tri desc.
        /// </summary>
        /// <param name="orderByDesc">Paramètre de tri desc</param>
        /// <param name="includes">Paramètre qui permet d'extraire les elements de navigation.</param>
        /// <returns>La liste des entités.</returns>
        Task<List<TEntite>> ToListOrderByDescAsync(Expression<Func<TEntite, object>> orderByDesc, params Expression<Func<TEntite, object>>[] includes);

        /// <summary>
        /// Méthode qui permet d'obtenir la liste des entités qui respectent une expression avec tri asc.
        /// </summary>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <param name="orderBy">Paramètre de tri asc</param>
        /// <param name="includes">Paramètre qui permet d'extraire les elements de navigation.</param>
        /// <returns>Une liste des entités qui respectent l'expression.</returns>
        Task<List<TEntite>> ToListOrderByAsync(Expression<Func<TEntite, bool>> expression, Expression<Func<TEntite, object>> orderBy, params Expression<Func<TEntite, object>>[] includes);

        /// <summary>
        /// Méthode qui permet d'obtenir la liste des entités qui respectent une expression avec tri.
        /// </summary>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <param name="orderByDesc">Paramètre de tri desc</param>
        /// <param name="includes">Paramètre qui permet d'extraire les elements de navigation.</param>
        /// <returns>Une liste des entités qui respectent l'expression.</returns>
        Task<List<TEntite>> ToListOrderByDescAsync(Expression<Func<TEntite, bool>> expression, Expression<Func<TEntite, object>> orderByDesc, params Expression<Func<TEntite, object>>[] includes);

        /// <summary>
        /// Méthode qui permet d'obtenir le top n du liste des entités qui respectent une expression avec tri asc.
        /// </summary>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <param name="maxElements">Paramètre top elements</param>
        /// <param name="orderBy">Paramètre de tri asc</param>
        /// <param name="includes">Paramètre qui permet d'extraire les elements de navigation.</param>
        /// <returns>Une liste des entités qui respectent l'expression.</returns>
        Task<List<TEntite>> ToTopListOrderByAsync(Expression<Func<TEntite, bool>> expression, int maxElements, Expression<Func<TEntite, object>> orderBy, params Expression<Func<TEntite, object>>[] includes);

        /// <summary>
        /// Méthode qui permet d'obtenir le top n du liste des entités qui respectent une expression avec tri desc.
        /// </summary>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <param name="maxElements">Paramètre top elements</param>
        /// <param name="orderByDesc">Paramètre de tri desc</param>
        /// <param name="includes">Paramètre qui permet d'extraire les elements de navigation.</param>
        /// <returns>Une liste des entités qui respectent l'expression.</returns>
        Task<List<TEntite>> ToTopListOrderByDescAsync(Expression<Func<TEntite, bool>> expression, int maxElements, Expression<Func<TEntite, object>> orderByDesc, params Expression<Func<TEntite, object>>[] includes);

        /// <summary>
        /// Méthode qui permet de mettre l'entité en état de création.
        /// </summary>
        /// <param name="entite">L'entité qui doit être ajoutée à la base de données.</param>
        void Creer(TEntite entite);

        /// <summary>
        /// Méthode qui permet de mettre à jour une entité.
        /// </summary>
        /// <param name="entite">L'entité qui doit être mise à jour dans la base de données.</param>
        void Modifier(TEntite entite);

        /// <summary>
        /// Méthode qui permet de supprimer une entité.
        /// </summary>
        /// <param name="entite">L'entité qui doit être supprimée de la base de données.</param>
        void Supprimer(TEntite entite);

        /// <summary>
        /// Méthode qui permet de mettre une liste des entités en état de création.
        /// </summary>
        /// <param name="entites">Liste des entités qui doit être ajoutée dans la base de données.</param>
        void CreerListe(List<TEntite> entites);

        /// <summary>
        /// Méthode qui permet de mettre à jour une liste des entités.
        /// </summary>
        /// <param name="entites">Liste des entités qui doit être mise à jour dans la base de données.</param>
        void ModifierListe(List<TEntite> entites);

        /// <summary>
        /// Méthode qui permet de supprimer une liste des entités.
        /// </summary>
        /// <param name="entites">Liste des entités qui doit être supprimée de la base de données.</param>
        void SupprimerListe(List<TEntite> entites);


    }
}