using Microsoft.Extensions.DependencyInjection;
using PFPME.Service.Interfaces;

using PFPME.ServicesCore.Interfaces.Actif.Ajouter;
using PFPME.ServicesCore.Interfaces.FileStorage.Ajouter;
using PFPME.ServicesCore.Interfaces.Fractionnement.Ajouter;
using PFPME.ServicesCore.Interfaces.FractionToken.Ajouter;
using PFPME.ServicesCore.Interfaces.Justificatif.Ajouter;
using PFPME.ServicesCore.Interfaces.Mailing.Ajouter;
using PFPME.ServicesCore.Interfaces.ParametreBlockchain.Ajouter;
using PFPME.ServicesCore.Interfaces.Proprietaire.Ajouter;
using PFPME.ServicesCore.Interfaces.ProprietaireToken.Ajouter;
using PFPME.ServicesCore.Interfaces.SecteurActivite.Ajouter;
using PFPME.ServicesCore.Interfaces.SmartContract.Ajouter;
using PFPME.ServicesCore.Interfaces.StandardToken.Ajouter;
using PFPME.ServicesCore.Interfaces.Statut.Ajouter;
using PFPME.ServicesCore.Interfaces.Token.Ajouter;
using PFPME.ServicesCore.Interfaces.TransactionActif.Ajouter;
using PFPME.ServicesCore.Interfaces.TypeActif.Ajouter;
using PFPME.ServicesCore.Interfaces.TypeProprietaire.Ajouter;
using PFPME.ServicesCore.Interfaces.User.Jwt;
using PFPME.ServicesCore.Services.Actif.Ajouter;
using PFPME.ServicesCore.Services.FileStorage.Ajouter;
using PFPME.ServicesCore.Services.Fractionnement.Ajouter;
using PFPME.ServicesCore.Services.FractionToken.Ajouter;
using PFPME.ServicesCore.Services.Mailing.Ajouter;
using PFPME.ServicesCore.Services.ParametreBlockchain.Ajouter;
using PFPME.ServicesCore.Services.Proprietaire.Ajouter;
using PFPME.ServicesCore.Services.ProprietaireToken.Ajouter;
using PFPME.ServicesCore.Services.SecteurActivite.Ajouter;
using PFPME.ServicesCore.Services.SmartContract.Ajouter;
using PFPME.ServicesCore.Services.StandardToken.Ajouter;
using PFPME.ServicesCore.Services.Statut.Ajouter;
using PFPME.ServicesCore.Services.Token.Ajouter;
using PFPME.ServicesCore.Services.TransactionActif.Ajouter;
using PFPME.ServicesCore.Services.TypeActif.Ajouter;
using PFPME.ServicesCore.Services.TypeProprietaire.Ajouter;
using PFPME.ServicesCore.Services.User.Jwt;

namespace PFPME.ServicesCore.InjectionDependances
{
    /// <summary>
    /// Classe qui permet de regrouper les actions à prendre lors de la configuration du système
    /// </summary>
    public static class AjouterServiceCollectionExtensions
    {
        /// <summary>
        /// Méthode qui permet d'ajouter au conteneur de dépendances des services
        /// </summary>
        /// <param name="serviceCollection">Conteneur de dépendances des service</param>
        public static void AjouterServicesCore(this IServiceCollection serviceCollection)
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
            serviceCollection.AddScoped<IJwtService, JwtService>();
            serviceCollection.AddScoped<IMailingService, MailingService>();
            serviceCollection.AddScoped<IJustificatifService, JustificatifService>();
            serviceCollection.AddScoped<IFileStorageService, FileStorageService>();


        }
    }
}