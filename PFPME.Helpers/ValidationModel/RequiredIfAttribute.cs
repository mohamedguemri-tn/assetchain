using System.ComponentModel.DataAnnotations;

namespace PFPME.Helpers.ValidationModel
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
    public class RequiredIfAttribute(String propertyName, Object desiredvalue) : RequiredAttribute()
    {
        private readonly string _propertyName = propertyName;
        private readonly object _desiredValue = desiredvalue;

        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            var property = context.ObjectType.GetProperty(_propertyName);
            if (property == null)
            {
                return new ValidationResult($"Propriété '{_propertyName}' introuvable sur l'objet {context.ObjectType.Name}.");
            }

            var requiredValue = property.GetValue(context.ObjectInstance);

            if (_desiredValue.Equals(requiredValue))
            {
                return base.IsValid(value, context);
            }

            return ValidationResult.Success;
        }
    }
}