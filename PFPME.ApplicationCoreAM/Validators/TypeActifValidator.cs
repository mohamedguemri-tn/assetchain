using FluentValidation;

namespace PFPME.ApplicationCoreAM.Validators
{
    public class TypeActifValidator : AbstractValidator<TypeActifModel>
    {
        public TypeActifValidator()
        {
            RuleFor(x => x.Code).NotEmpty().MaximumLength(5);
            RuleFor(x => x.ObjetGroup).NotEmpty().MaximumLength(5);
            RuleFor(x => x.Libelle).NotEmpty().MaximumLength(250);
        }
    }
}