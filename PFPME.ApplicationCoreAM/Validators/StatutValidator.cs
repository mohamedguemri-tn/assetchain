using FluentValidation;

namespace PFPME.ApplicationCoreAM.Validators
{
    public class StatutValidator : AbstractValidator<StatutModel>
    {
        public StatutValidator()
        {
            RuleFor(x => x.Code).NotEmpty().MaximumLength(5);
            RuleFor(x => x.ObjetGroup).NotEmpty().MaximumLength(30);
            RuleFor(x => x.Libelle).NotEmpty().MaximumLength(50);
            RuleFor(x => x.OrdreAffichage).GreaterThan(0);
        }
    }
}