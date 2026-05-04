using System.ComponentModel.DataAnnotations;

namespace PFPME.Helpers.ValidationModel
{
    public class DateGreathThanAttribute(string otherPropertyName) : ValidationAttribute
    {
        private readonly string _otherPropertyName = otherPropertyName;

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var property = validationContext.ObjectType.GetProperty(_otherPropertyName);
            if (property == null)
            {
                return new ValidationResult($"Propriété inconnue : {_otherPropertyName}");
            }

            var otherValue = property.GetValue(validationContext.ObjectInstance) as DateTime?;
            var dateValue = value as DateTime?;

            if (otherValue == null || dateValue == null)
            {
                return ValidationResult.Success; // Considère que null est valide
            }

            if (dateValue <= otherValue)
            {
                return new ValidationResult(ErrorMessage ?? $"La date doit être strictement supérieure à {_otherPropertyName}.");
            }

            return ValidationResult.Success;
        }
    }
}