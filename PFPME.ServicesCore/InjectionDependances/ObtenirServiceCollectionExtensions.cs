using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.Actif.Obtenir;
using PFPME.ServicesCore.Interfaces.FileStorage.Obtenir;
using PFPME.ServicesCore.Interfaces.Fractionnement.Obtenir;
using PFPME.ServicesCore.Interfaces.FractionToken.Obtenir;
using PFPME.ServicesCore.Interfaces.Justificatif.Obtenir;
using PFPME.ServicesCore.Interfaces.ParametreBlockchain.Obtenir;
using PFPME.ServicesCore.Interfaces.Proprietaire.Obtenir;
using PFPME.ServicesCore.Interfaces.ProprietaireToken.Obtenir;
using PFPME.ServicesCore.Interfaces.SecteurActivite.Obtenir;
using PFPME.ServicesCore.Interfaces.SmartContract.Obtenir;
using PFPME.ServicesCore.Interfaces.StandardToken.Obtenir;
using PFPME.ServicesCore.Interfaces.Statut.Obtenir;
using PFPME.ServicesCore.Interfaces.Token.Obtenir;
using PFPME.ServicesCore.Interfaces.TransactionActif.Obtenir;
using PFPME.ServicesCore.Interfaces.TypeActif.Obtenir;
using PFPME.ServicesCore.Interfaces.TypeProprietaire.Obtenir;
using PFPME.ServicesCore.Services.Actif.Obtenir;
using PFPME.ServicesCore.Services.FileStorage.Obtenir;
using PFPME.ServicesCore.Services.Fractionnement.Obtenir;
using PFPME.ServicesCore.Services.FractionToken.Obtenir;
using PFPME.ServicesCore.Services.Justificatif.Obtenir;
using PFPME.ServicesCore.Services.ParametreBlockchain.Obtenir;
using PFPME.ServicesCore.Services.Proprietaire.Obtenir;
using PFPME.ServicesCore.Services.ProprietaireToken.Obtenir;
using PFPME.ServicesCore.Services.SecteurActivite.Obtenir;
using PFPME.ServicesCore.Services.SmartContract.Obtenir;
using PFPME.ServicesCore.Services.StandardToken.Obtenir;
using PFPME.ServicesCore.Services.Statut.Obtenir;
using PFPME.ServicesCore.Services.Token.Obtenir;
using PFPME.ServicesCore.Services.TransactionActif.Obtenir;
using PFPME.ServicesCore.Services.TypeActif.Obtenir;
using PFPME.ServicesCore.Services.TypeProprietaire.Obtenir;

namespace PFPME.ServicesCore.InjectionDependances
{
    /// <summary>
    /// Classe qui permet de regrouper les actions à prendre lors de la configuration du système
    /// </summary>
    public static class ObtenirServiceCollectionExtensions
    {
        /// <summary>
        /// Méthode qui permet d'ajouter au conteneur de dépendances des services
        /// </summary>
        /// <param name="serviceCollection">Conteneur de dépendances des service</param>
        public static void ObtenirServicesCore(this IServiceCollection serviceCollection)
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
            serviceCollection.AddScoped<IJustificatifService, PFPME.ServicesCore.Services.Justificatif.Obtenir.JustificatifService>();
            serviceCollection.AddScoped<IFileStorageService, FileStorageService>();
        }
    }
}