using System.ComponentModel.DataAnnotations;

namespace PFPME.Helpers.ValidationModel
{
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class DateGreathThanOrEqualAttribute(string otherPropertyName) : ValidationAttribute
    {
        private readonly string _otherPropertyName = otherPropertyName;

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var property = validationContext.ObjectType.GetProperty(_otherPropertyName);
            if (property == null)
            {
                return new ValidationResult($"Propriété inconnue : {_otherPropertyName}");
            }

            var otherValue = property.GetValue(validationContext.ObjectInstance);
            if (otherValue == null || value == null)
            {
                return ValidationResult.Success; // On considère qu'une valeur nulle est valide
            }

            if (otherValue is DateTime otherDate && value is DateTime dateValue)
            {
                if (dateValue < otherDate)
                {
                    return new ValidationResult(ErrorMessage ?? $"La date doit être supérieure ou égale à {_otherPropertyName}.");
                }
            }
            else
            {
                return new ValidationResult($"Les valeurs des propriétés doivent être de type DateTime.");
            }

            return ValidationResult.Success;
        }
    }
}