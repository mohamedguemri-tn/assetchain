using System.ComponentModel.DataAnnotations;

namespace PFPME.Helpers.ValidationModel
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
    public class RegularExpressionIfAttribute(
        String propertyName,
        Object desiredvalue,
        string pattern,
        bool inverse = false) : RegularExpressionAttribute(pattern)
    {
        private readonly string _propertyName = propertyName;
        private readonly object _desiredValue = desiredvalue;
        private readonly bool _inverse = inverse;

        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            var property = context.ObjectType.GetProperty(_propertyName);
            if (property == null)
            {
                return new ValidationResult($"Propriété '{_propertyName}' introuvable sur l'objet {context.ObjectType.Name}.");
            }

            var propertyValue = property.GetValue(context.ObjectInstance)?.ToString();
            var desiredValueStr = _desiredValue.ToString();

            bool condition = _inverse ? propertyValue != desiredValueStr : propertyValue == desiredValueStr;

            if (condition)
            {
                return base.IsValid(value, context);
            }

            return ValidationResult.Success;
        }
    }
}