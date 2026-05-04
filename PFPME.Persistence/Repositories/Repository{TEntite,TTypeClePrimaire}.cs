using Microsoft.EntityFrameworkCore;
using PFPME.Persistence.Data;
using PFPME.Persistence.Entities.Bases;
using PFPME.Persistence.Extensions;
using PFPME.Persistence.Interfaces;
using System.Linq.Expressions;

namespace PFPME.Persistence.Repositories
{
    /// <summary>
    /// Classe qui représente l'implémentation de base pour le Repository Pattern.
    /// </summary>
    /// <typeparam name="TEntite">Paramètre générique qui représente le type de l'entité pour le Repository Pattern.</typeparam>
    /// <typeparam name="TTypeClePrimaire">Paramètre générique qui représente le type de la clé primaire.</typeparam>
    public class Repository<TEntite, TTypeClePrimaire> : IRepository<TEntite, TTypeClePrimaire>
      where TEntite : Entite<TTypeClePrimaire>
    {
        /// <summary>
        /// Propriété qui représente le contexte de la base de données.
        /// </summary>
        protected PFPmeDbContext Context { get; }
        /// <summary>
        /// Propriété qui retourne la table de l'entité provenant du contexte de la base de données.
        /// </summary>
        protected DbSet<TEntite> Table => Context.Set<TEntite>();

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="Repository{TEntite, TTypeClePrimaire}"/>.
        /// </summary>
        /// <param name="context">Paramètre qui représente le contexte de la base de données.</param>
        public Repository(PFPmeDbContext context)
        {
            Context = context;
        }

        /// <summary>
        /// Méthode qui permet d'obtenir une entité par son Id.
        /// </summary>
        /// <param name="id">Paramètre qui représente le Id de l'entité recherchée.</param>
        /// <param name="includes">Les entités de navigation à inclure.</param>
        /// <returns>L'entité si elle existe, sinon null.</returns>
        public virtual async Task<TEntite> GetByIdAsync(TTypeClePrimaire id, params Expression<Func<TEntite, object>>[] includes)
        {
            return await Table.AsQueryable().IncludeMultiple(includes).AsNoTracking().FirstOrDefaultAsync(CreerExpressionPourComparerId(id));
        }

        /// <summary>
        /// Méthode qui permet d'obtenir la première entité.
        /// </summary>
        /// <returns>La première entité, sinon null si aucune entité.</returns>
        public async Task<TEntite> FirstOrDefaultAsync()
        {
            return await Table.AsNoTracking().FirstOrDefaultAsync();
        }

        /// <summary>
        /// Méthode qui permet d'obtenir la première entité qui respecte une expression.
        /// </summary>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <param name="includes">inclus les elements enfants</param>
        /// <returns>La première entité qui respecte l'expression, sinon null si aucune entité ne respecte l'expression.</returns>
        public virtual async Task<TEntite> FirstOrDefaultAsync(Expression<Func<TEntite, bool>> expression, params Expression<Func<TEntite, object>>[] includes)
        {
            return await Table.AsQueryable().IncludeMultiple(includes).AsNoTracking().FirstOrDefaultAsync(expression);
        }

        /// <summary>
        /// Méthode qui permet d'obtenir la dernière entité.
        /// </summary>
        /// <returns>La dernière entité, sinon null si aucune entité.</returns>
        public async Task<TEntite> LastOrDefaultAsync()
        {
            return await Table.AsNoTracking().LastOrDefaultAsync();
        }

        /// <summary>
        /// Méthode qui permet d'obtenir la dernière entité qui respecte une expression.
        /// </summary>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <param name="includes">inclus les elements enfants</param>
        /// <returns>La dernière entité qui respecte l'expression, sinon null si aucune entité ne respecte l'expression.</returns>
        public virtual async Task<TEntite> LastOrDefaultAsync(Expression<Func<TEntite, bool>> expression, params Expression<Func<TEntite, object>>[] includes)
        {
            return await Table.AsQueryable().IncludeMultiple(includes).AsNoTracking().LastOrDefaultAsync(expression);
        }

        /// <summary>
        /// Méthode qui permet d'obtenir le nombre d'entités.
        /// </summary>
        /// <returns>Le nombre d'entités dans la table.</returns>
        public virtual async Task<int> CountAsync()
        {
            return await Table.CountAsync();
        }

        /// <summary>
        /// Méthode qui permet d'obtenir le nombre d'entités qui respectent une expression.
        /// </summary>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <returns>Le nombre d'entités dans la table qui respectent l'expression en paramètre.</returns>
        public virtual async Task<int> CountAsync(Expression<Func<TEntite, bool>> expression)
        {
            return await Table.CountAsync(expression);
        }

        /// <summary>
        /// Méthode qui permet de savoir si une entité existe selon l'expression.
        /// </summary>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <returns>Vrai si au moins une entité respecte l'expression, sinon retourne faux.</returns>
        public virtual async Task<bool> ExistAsync(Expression<Func<TEntite, bool>> expression)
        {
            return await Table.AnyAsync(expression);
        }

        /// <summary>
        /// Méthode qui permet d'obtenir la liste des entités.
        /// </summary>
        /// <param name="includes">Paramètre qui permet d'extraire les elements de navigation.</param>
        /// <returns>La liste des entités.</returns>
        public virtual async Task<List<TEntite>> ToListAsync(params Expression<Func<TEntite, object>>[] includes)
        {
            return await Table.AsQueryable().IncludeMultiple(includes).AsNoTracking().ToListAsync();
        }

        /// <summary>
        /// Méthode qui permet d'obtenir la liste des entités qui respectent une expression.
        /// </summary>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <param name="includes">Paramètre qui permet d'extraire les elements de navigation.</param>
        /// <returns>Une liste des entités qui respectent l'expression.</returns>
        public virtual async Task<List<TEntite>> ToListAsync(Expression<Func<TEntite, bool>> expression, params Expression<Func<TEntite, object>>[] includes)
        {
            return await Table.AsQueryable().IncludeMultiple(includes).AsNoTracking().Where(expression).ToListAsync();
        }

        /// <summary>
        /// Méthode qui permet d'obtenir une liste projetée d'entités en fonction d'une condition.
        /// </summary>
        /// <typeparam name="TProjection">Le type de la projection.</typeparam>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <param name="projection">Paramètre qui représente la projection des données.</param>
        /// <param name="includes">Paramètre qui permet d'extraire les elements de navigation.</param>
        /// <returns>Une liste des données projetées.</returns>
        public async Task<List<TProjection>> ToListProjectedAsync<TProjection>(Expression<Func<TEntite, bool>> expression, Expression<Func<TEntite, TProjection>> projection, params Expression<Func<TEntite, object>>[] includes)
        {
            return await Table.AsQueryable().IncludeMultiple(includes).AsNoTracking().Where(expression).Select(projection).Distinct().ToListAsync();
        }

        /// <summary>
        /// Méthode qui permet d'obtenir le top X de la liste des entités qui respectent une expression.
        /// </summary>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <param name="maxElements">Paramètre qui représente le top X de la liste des entités.</param>
        /// <param name="includes">Paramètre qui permet d'extraire les elements de navigation.</param>
        /// <returns>Une liste des entités qui respectent l'expression.</returns>
        public virtual async Task<List<TEntite>> ToTopListAsync(Expression<Func<TEntite, bool>> expression, int maxElements, params Expression<Func<TEntite, object>>[] includes)
        {
            return await Table.AsQueryable().IncludeMultiple(includes).AsNoTracking().Where(expression).Take(maxElements).ToListAsync();
        }

        /// <summary>
        /// Méthode qui permet d'obtenir la liste des entités avec tri asc.
        /// </summary>
        /// <param name="orderBy">Paramètre de tri asc</param>
        /// <param name="includes">Paramètre qui permet d'extraire les elements de navigation.</param>
        /// <returns>La liste des entités.</returns>
        public virtual async Task<List<TEntite>> ToListOrderByAsync(Expression<Func<TEntite, object>> orderBy, params Expression<Func<TEntite, object>>[] includes)
        {
            return await Table.AsQueryable().IncludeMultiple(includes).AsNoTracking().OrderBy(orderBy).ToListAsync();
        }

        /// <summary>
        /// Méthode qui permet d'obtenir la liste des entités avec tri desc.
        /// </summary>
        /// <param name="orderByDesc">Paramètre de tri desc</param>
        /// <param name="includes">Paramètre qui permet d'extraire les elements de navigation.</param>
        /// <returns>La liste des entités.</returns>
        public virtual async Task<List<TEntite>> ToListOrderByDescAsync(Expression<Func<TEntite, object>> orderByDesc, params Expression<Func<TEntite, object>>[] includes)
        {
            return await Table.AsQueryable().IncludeMultiple(includes).AsNoTracking().OrderByDescending(orderByDesc).ToListAsync();
        }

        /// <summary>
        /// Méthode qui permet d'obtenir la liste des entités qui respectent une expression avec tri asc.
        /// </summary>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <param name="orderBy">Paramètre de tri asc</param>
        /// <param name="includes">Paramètre qui permet d'extraire les elements de navigation.</param>
        /// <returns>Une liste des entités qui respectent l'expression.</returns>
        public virtual async Task<List<TEntite>> ToListOrderByAsync(Expression<Func<TEntite, bool>> expression, Expression<Func<TEntite, object>> orderBy, params Expression<Func<TEntite, object>>[] includes)
        {
            return await Table.AsQueryable().IncludeMultiple(includes).AsNoTracking().Where(expression).OrderBy(orderBy).ToListAsync();
        }

        /// <summary>
        /// Méthode qui permet d'obtenir la liste des entités qui respectent une expression avec tri.
        /// </summary>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <param name="orderByDesc">Paramètre de tri desc</param>
        /// <param name="includes">Paramètre qui permet d'extraire les elements de navigation.</param>
        /// <returns>Une liste des entités qui respectent l'expression.</returns>
        public virtual async Task<List<TEntite>> ToListOrderByDescAsync(Expression<Func<TEntite, bool>> expression, Expression<Func<TEntite, object>> orderByDesc, params Expression<Func<TEntite, object>>[] includes)
        {
            return await Table.AsQueryable().IncludeMultiple(includes).AsNoTracking().Where(expression).OrderByDescending(orderByDesc).ToListAsync();
        }

        /// <summary>
        /// Méthode qui permet d'obtenir le top n du liste des entités qui respectent une expression avec tri asc.
        /// </summary>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <param name="maxElements">Paramètre top elements</param>
        /// <param name="orderBy">Paramètre de tri asc</param>
        /// <param name="includes">Paramètre qui permet d'extraire les elements de navigation.</param>
        /// <returns>Une liste des entités qui respectent l'expression.</returns>
        public virtual async Task<List<TEntite>> ToTopListOrderByAsync(Expression<Func<TEntite, bool>> expression, int maxElements, Expression<Func<TEntite, object>> orderBy, params Expression<Func<TEntite, object>>[] includes)
        {
            return await Table.AsQueryable().IncludeMultiple(includes).AsNoTracking().Where(expression).OrderBy(orderBy).Take(maxElements).ToListAsync();
        }

        /// <summary>
        /// Méthode qui permet d'obtenir le top n du liste des entités qui respectent une expression avec tri desc.
        /// </summary>
        /// <param name="expression">Paramètre qui représente l'expression de recherche sur l'entité.</param>
        /// <param name="maxElements">Paramètre top elements</param>
        /// <param name="orderByDesc">Paramètre de tri desc</param>
        /// <param name="includes">Paramètre qui permet d'extraire les elements de navigation.</param>
        /// <returns>Une liste des entités qui respectent l'expression.</returns>
        public virtual async Task<List<TEntite>> ToTopListOrderByDescAsync(Expression<Func<TEntite, bool>> expression, int maxElements, Expression<Func<TEntite, object>> orderByDesc, params Expression<Func<TEntite, object>>[] includes)
        {
            return await Table.AsQueryable().IncludeMultiple(includes).AsNoTracking().Where(expression).OrderByDescending(orderByDesc).Take(maxElements).ToListAsync();
        }

        /// <summary>
        /// Méthode qui permet de mettre l'entité en état de création.
        /// </summary>
        /// <param name="entite">L'entité qui doit être ajoutée dans la base de données.</param>
        public virtual void Creer(TEntite entite)
        {
            Context.Add(entite);
        }

        /// <summary>
        /// Méthode qui permet de mettre à jour une entité.
        /// Les entités enfants ne sont pas sauvegardées.
        /// </summary>
        /// <param name="entite">L'entité qui doit être mise à jour dans la base de données.</param>
        public void Modifier(TEntite entite)
        {
            if (!Exists(entite))
            {
                Context.Update(entite);
            }
        }

        /// <summary>
        /// Méthode qui permet de supprimer une entité.
        /// </summary>
        /// <param name="entite">L'entité qui doit être supprimée de la base de données.</param>
        public void Supprimer(TEntite entite)
        {
            Context.Remove(entite);
        }

        /// <summary>
        /// Méthode qui permet de mettre une liste des entités en état de création.
        /// </summary>
        /// <param name="entites">List des entités qui doit être ajoutée dans la base de données.</param>
        public virtual void CreerListe(List<TEntite> entites)
        {
            if (entites != null && entites.Any())
            {
                Context.AddRange(entites);
            }
        }

        /// <summary>
        /// Méthode qui permet de mettre à jour une liste des entités.
        /// </summary>
        /// <param name="entites">List des entités qui doit être mise à jour dans la base de données.</param>
        public void ModifierListe(List<TEntite> entites)
        {
            if (entites != null && entites.Any())
            {
                var entitesNoTracker = entites.Where(entite => !Exists(entite)).ToList();
                if (entitesNoTracker.Any())
                {
                    Context.UpdateRange(entitesNoTracker);
                }
            }
        }

        /// <summary>
        /// Méthode qui permet de supprimer une liste des entités.
        /// </summary>
        /// <param name="entites">Liste des entités qui doit être supprimée de la base de données.</param>
        public void SupprimerListe(List<TEntite> entites)
        {
            if (entites != null && entites.Any())
            {
                Context.RemoveRange(entites);
            }
        }

        /// <summary>
        /// Méthode qui permet de créer une expression d'égalité pour le Id.
        /// Cette méthode est nécessaire pour le Repository Pattern lorsque le Id n'est pas un type connu d'avance.
        /// </summary>
        /// <param name="id">Paramètre qui représente le Id de l'entité recherchée.</param>
        /// <returns>Une expression d'égalité pour le Id.</returns>
        protected virtual Expression<Func<TEntite, bool>> CreerExpressionPourComparerId(TTypeClePrimaire id)
        {
            var lambdaParam = Expression.Parameter(typeof(TEntite));
            //var leftExpression = Expression.PropertyOrField(lambdaParam, "Id");
            var leftExpression = Expression.PropertyOrField(lambdaParam, nameof(IEntite<TTypeClePrimaire>.Id));

            var valeurId = Convert.ChangeType(id, typeof(TTypeClePrimaire));
            Expression<Func<object>> closure = () => valeurId;

            var rightExpression = Expression.Convert(closure.Body, leftExpression.Type);
            var lambdaBody = Expression.Equal(leftExpression, rightExpression);

            return Expression.Lambda<Func<TEntite, bool>>(lambdaBody, lambdaParam);
        }

        private bool Exists(TEntite entity)
        {
            return Context.ChangeTracker.Entries<TEntite>().Any(e => e.Entity.Id.Equals(entity.Id));
        }
    }
}