using Microsoft.Extensions.DependencyInjection;
using PFPME.Infrastructure.Mapping.Obtenir.Profiles;

namespace PFPME.Infrastructure.Mapping.Obtenir
{
    /// <summary>
    /// Classe qui permet de regrouper les actions à prendre lors de la configuration du système
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Méthode qui permet d'ajouter AutoMapper.
        /// </summary>
        /// <param name="serviceCollection">Conteneur de dépendances</param>
        public static void ObtenirAutoMapper(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddAutoMapper(
                typeof(ParmtBlkChnProfile)
                , typeof(StatutProfile)
                , typeof(TypeProprietaireProfile)
                , typeof(ProprietaireTokenProfile)
                , typeof(SecteurActiviteProfile)
                , typeof(TypeActifProfile)
                , typeof(ProprietaireProfile)
                , typeof(ActifProfile)
                , typeof(SmartContractProfile)
                , typeof(StandardTokenProfile)
                , typeof(TokenProfile)
                , typeof(FractionTokenProfile)
                , typeof(FractionmntProfile)
                , typeof(TransactActifProfile)
                );
        }
    }
}