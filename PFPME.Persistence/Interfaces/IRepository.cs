using Microsoft.AspNetCore.Identity;

namespace PFPME.Persistence.Interfaces
{
    /// <summary>
    /// Interface qui représente la base du Repository Pattern pour les entités.
    /// </summary>
    /// <typeparam name="TEntite">Paramètre générique qui représente l'entité qui doit implémenter <see cref="IEntite{T}"/>.</typeparam>
    public interface IRepository<TEntite> : IRepository<TEntite, int>
        where TEntite : IEntite<int>
    {
    }

}