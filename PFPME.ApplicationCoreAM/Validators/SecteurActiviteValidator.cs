using FluentValidation;

namespace PFPME.ApplicationCoreAM.Validators
{
    public class SecteurActiviteValidator : AbstractValidator<SecteurActiviteModel>
    {
        public SecteurActiviteValidator()
        {
            RuleFor(x => x.Code).NotEmpty().MaximumLength(5);
            RuleFor(x => x.Libelle).NotEmpty().MaximumLength(250);
        }
    }
}