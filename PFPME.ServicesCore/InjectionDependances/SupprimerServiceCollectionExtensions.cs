using Microsoft.Extensions.DependencyInjection;
using PFPME.ServicesCore.Interfaces.Actif.Supprimer;
using PFPME.ServicesCore.Interfaces.Fractionnement.Supprimer;
using PFPME.ServicesCore.Interfaces.FractionToken.Supprimer;
using PFPME.ServicesCore.Interfaces.ParametreBlockchain.Supprimer;
using PFPME.ServicesCore.Interfaces.Proprietaire.Supprimer;
using PFPME.ServicesCore.Interfaces.ProprietaireToken.Supprimer;
using PFPME.ServicesCore.Interfaces.SecteurActivite.Supprimer;
using PFPME.ServicesCore.Interfaces.SmartContract.Supprimer;
using PFPME.ServicesCore.Interfaces.StandardToken.Supprimer;
using PFPME.ServicesCore.Interfaces.Statut.Supprimer;
using PFPME.ServicesCore.Interfaces.Token.Supprimer;
using PFPME.ServicesCore.Interfaces.TransactionActif.Supprimer;
using PFPME.ServicesCore.Interfaces.TypeActif.Supprimer;
using PFPME.ServicesCore.Interfaces.TypeProprietaire.Supprimer;
using PFPME.ServicesCore.Services.Actif.Supprimer;
using PFPME.ServicesCore.Services.Fractionnement.Supprimer;
using PFPME.ServicesCore.Services.FractionToken.Supprimer;
using PFPME.ServicesCore.Services.ParametreBlockchain.Supprimer;
using PFPME.ServicesCore.Services.Proprietaire.Supprimer;
using PFPME.ServicesCore.Services.ProprietaireToken.Supprimer;
using PFPME.ServicesCore.Services.SecteurActivite.Supprimer;
using PFPME.ServicesCore.Services.SmartContract.Supprimer;
using PFPME.ServicesCore.Services.StandardToken.Supprimer;
using PFPME.ServicesCore.Services.Statut.Supprimer;
using PFPME.ServicesCore.Services.Token.Supprimer;
using PFPME.ServicesCore.Services.TransactionActif.Supprimer;
using PFPME.ServicesCore.Services.TypeActif.Supprimer;
using PFPME.ServicesCore.Services.TypeProprietaire.Supprimer;

namespace PFPME.ServicesCore.InjectionDependances
{
    /// <summary>
    /// Classe qui permet de regrouper les actions à prendre lors de la configuration du système
    /// </summary>
    public static class SupprimerServiceCollectionExtensions
    {
        /// <summary>
        /// Méthode qui permet d'ajouter au conteneur de dépendances des services
        /// </summary>
        /// <param name="serviceCollection">Conteneur de dépendances des service</param>
        public static void SupprimerServicesCore(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IParmBlockchainService, ParmBlockchainService>();
            serviceCollection.AddScoped<ISecteurActiviteService, SecteurActiviteService>();
            serviceCollection.AddScoped<IStatutService, StatutService>();
            serviceCollection.AddScoped<ITypeActifService, TypeActifService>();
            serviceCollection.AddScoped<ITypeProprietaireService, TypeProprietaireService>();
            serviceCollection.AddScoped<IProprietaireService, ProprietaireService>();
            serviceCollection.AddScoped<IActifService, ActifService>();
            serviceCollection.AddScoped<ISmartContractService, SmartContractService>();
            serviceCollection.AddScoped<IStandardTokenService, StandardTokenService>();
            serviceCollection.AddScoped<ITokenService, TokenService>();
            serviceCollection.AddScoped<IFractionTokenService, FractionTokenService>();
            serviceCollection.AddScoped<IProprietaireTokenService, ProprietaireTokenService>();
            serviceCollection.AddScoped<ITransactionActifService, TransactionActifService>();
            serviceCollection.AddScoped<IFractionnementTokenService, FractionnementTokenService>();
        }
    }
}