using PFPME.Helpers.Models;

namespace PFPME.Models.Extensions
{
    public static class AuthorizationModelExtension
    {
        public static void ApplyAuthorization<T>(this IEnumerable<T> listModel, bool peutVisualiser, bool peutModifier, bool peutSupprimer)
            where T : IAuthorizableModel
        {
            foreach (var model in listModel)
            {
                model.ApplyAuthorization(peutVisualiser, peutModifier, peutSupprimer);
            }
        }

        public static void ApplyAuthorization<T>(this T model, bool peutVisualiser, bool peutModifier, bool peutSupprimer)
            where T : IAuthorizableModel
        {
            model.PeutEtreModifie = peutModifier;
            model.PeutEtreVisualise = peutVisualiser;
            model.PeutEtreSupprime = peutSupprimer;
        }

        //public static void ApplyAuthorizationTous<T>(this T model, IdentityUser user)
        //where T : IAuthorizableModel
        //{
        //    model.PeutEtreVisualise = model.PeutEtreVisualise || user.PeutConsulterTous();
        //    model.PeutEtreModifie = model.PeutEtreModifie || user.PeutModifierTous();
        //    model.PeutEtreSupprime = model.PeutEtreSupprime || user.PeutSupprimerTous();
        //}
    }
}