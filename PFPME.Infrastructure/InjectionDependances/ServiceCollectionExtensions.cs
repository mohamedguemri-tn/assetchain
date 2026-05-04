using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using PFPME.Persistence.Data;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.Persistence.Repositories;
using PFPME.Persistence.UnitOfWork;
using System;


namespace PFPME.Infrastructure.InjectionDependances
{
    /// <summary>
    /// Classe qui permet de regrouper les actions à prendre lors de la configuration du système
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Méthode qui permet d'ajouter au conteneur de dépendances de la couche persistence.
        /// </summary>
        /// <param name="serviceCollection">Conteneur de dépendances</param>
        /// <param name="configuration">Configuration du système</param>
        /// <param name="timeOut">Le temps d'attente pour une appel BD (60 secondes par défaut)</param>
        public static void AjouterInfrastructure(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IUnitOfWork, UnitOfWork>();
            serviceCollection.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            serviceCollection.AddScoped(typeof(IRepository<,>), typeof(Repository<,>));
          
            // Register Identity Repository with all generic parameters
        /*    serviceCollection.AddScoped<
                IIdentityRepository<PFPmeUser, PFPmeRole, PFPmeUserRole, PFPmeUserOperation, int>,
                IdentityRepository<PFPmeUser, PFPmeRole, PFPmeUserRole, PFPmeUserOperation, int>>();*/

            serviceCollection.AddIdentityCore<PFPmeUser>()
                        .AddRoles<PFPmeRole>()
                        .AddEntityFrameworkStores<PFPmeDbContext>();

            serviceCollection.AddScoped<IPasswordHasher<PFPmeUser>, PasswordHasher<PFPmeUser>>();
          
        }
    }
}