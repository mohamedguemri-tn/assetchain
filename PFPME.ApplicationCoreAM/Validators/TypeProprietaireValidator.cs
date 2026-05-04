using FluentValidation;

namespace PFPME.ApplicationCoreAM.Validators
{
    public class TypeProprietaireValidator : AbstractValidator<TypeProprietaireModel>
    {
        public TypeProprietaireValidator()
        {
            RuleFor(x => x.Code).NotEmpty().MaximumLength(5);
            RuleFor(x => x.Libelle).NotEmpty().MaximumLength(250);
        }
    }
}