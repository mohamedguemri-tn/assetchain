using FluentValidation;

namespace PFPME.ApplicationCoreAM.Validators
{
    public class ParmBlockchainValidator : AbstractValidator<ParmBlockchainModel>
    {
        public ParmBlockchainValidator()
        {
            RuleFor(x => x.ObjetGroup).NotEmpty().MaximumLength(5);
            RuleFor(x => x.Cle).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Valeur).NotEmpty().MaximumLength(250);
        }
    }
}