using Microsoft.EntityFrameworkCore;
using PFPME.Persistence.Data;
using PFPME.Persistence.Entities.Bases;
using PFPME.Persistence.Extensions;
using PFPME.Persistence.Interfaces;
using System.Linq.Expressions;

namespace PFPME.Persistence.Repositories
{
    /// <summary>
    /// Classe qui représente l'implémentation de base pour le Repository Pattern dont l'entité possède un nombre (int) comme clé primaire.
    /// </summary>
    /// <typeparam name="TEntite">Paramètre générique qui représente le type de l'entité pour le Repository Pattern.</typeparam>
    public class Repository<TEntite> : Repository<TEntite, int>, IRepository<TEntite>
      where TEntite : Entite
    {
        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="Repository{TEntite}"/>.
        /// </summary>
        /// <param name="context">Contexte pour la base de données</param>
        public Repository(PFPmeDbContext context) : base(context)
        {
        }

        /// <summary>
        /// Méthode qui permet d'obtenir une entité par son Id.
        /// </summary>
        /// <param name="id">Paramètre qui représente le Id de l'entité recherchée.</param>
        /// <param name="includes">Les entités de navigation à inclure.</param>
        /// <returns>L'entité si elle existe, sinon null.</returns>
        public override async Task<TEntite> GetByIdAsync(int id, params Expression<Func<TEntite, object>>[] includes)
        {
            return await Table.AsQueryable().IncludeMultiple(includes).FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}