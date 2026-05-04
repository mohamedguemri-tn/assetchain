using Microsoft.Extensions.DependencyInjection;
using PFPME.ServicesCore.Interfaces.Actif.Modifier;
using PFPME.ServicesCore.Interfaces.Fractionnement.Modifier;
using PFPME.ServicesCore.Interfaces.FractionToken.Modifier;
using PFPME.ServicesCore.Interfaces.ParametreBlockchain.Modifier;
using PFPME.ServicesCore.Interfaces.Proprietaire.Modifier;
using PFPME.ServicesCore.Interfaces.ProprietaireToken.Modifier;
using PFPME.ServicesCore.Interfaces.SecteurActivite.Modifier;
using PFPME.ServicesCore.Interfaces.SmartContract.Modifier;
using PFPME.ServicesCore.Interfaces.StandardToken.Modifier;
using PFPME.ServicesCore.Interfaces.Statut.Modifier;
using PFPME.ServicesCore.Interfaces.Token.Modifier;
using PFPME.ServicesCore.Interfaces.TransactionActif.Modifier;
using PFPME.ServicesCore.Interfaces.TypeActif.Modifier;
using PFPME.ServicesCore.Interfaces.TypeProprietaire.Modifier;
using PFPME.ServicesCore.Services.Actif.Modifier;
using PFPME.ServicesCore.Services.Fractionnement.Modifier;
using PFPME.ServicesCore.Services.FractionToken.Modifier;
using PFPME.ServicesCore.Services.ParametreBlockchain.Modifier;
using PFPME.ServicesCore.Services.Proprietaire.Modifier;
using PFPME.ServicesCore.Services.ProprietaireToken.Modifier;
using PFPME.ServicesCore.Services.SecteurActivite.Modifier;
using PFPME.ServicesCore.Services.SmartContract.Modifier;
using PFPME.ServicesCore.Services.StandardToken.Modifier;
using PFPME.ServicesCore.Services.Statut.Modifier;
using PFPME.ServicesCore.Services.Token.Modifier;
using PFPME.ServicesCore.Services.TransactionActif.Modifier;
using PFPME.ServicesCore.Services.TypeActif.Modifier;
using PFPME.ServicesCore.Services.TypeProprietaire.Modifier;

namespace PFPME.ServicesCore.InjectionDependances
{
    /// <summary>
    /// Classe qui permet de regrouper les actions à prendre lors de la configuration du système
    /// </summary>
    public static class ModifierServiceCollectionExtensions
    {
        /// <summary>
        /// Méthode qui permet d'ajouter au conteneur de dépendances des services
        /// </summary>
        /// <param name="serviceCollection">Conteneur de dépendances des service</param>
        public static void ModifierServicesCore(this IServiceCollection serviceCollection)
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