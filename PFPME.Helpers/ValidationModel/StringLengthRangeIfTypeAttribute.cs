using System.ComponentModel.DataAnnotations;

namespace PFPME.Helpers.ValidationModel
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
    public class StringLengthRangeIfTypeAttribute : ValidationAttribute
    {
        public int Minimum { get; }
        public int Maximum { get; }
        public List<string> ListCodType { get; }
        public bool Inverse { get; }

        public StringLengthRangeIfTypeAttribute(int minimum, int maximum, string[] listCodType, string errorMessage, bool inverse = false)
        {
            Minimum = minimum;
            Maximum = maximum;
            ListCodType = listCodType?.ToList() ?? new List<string>();
            ErrorMessage = errorMessage;
            Inverse = inverse;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var property = validationContext.ObjectType.GetProperty("CodType");
            if (property == null)
            {
                return new ValidationResult($"Propriété inconnue : CodType");
            }

            var codTypeValue = property.GetValue(validationContext.ObjectInstance)?.ToString();
            var strValue = value as string;

            if (!string.IsNullOrEmpty(strValue))
            {
                int length = strValue.Length;
                bool isInvalidLength = length < Minimum || length > Maximum;
                bool conditionMatches = ListCodType.Any(c => string.Equals(c, codTypeValue, StringComparison.OrdinalIgnoreCase));

                if (isInvalidLength && ((Inverse && !conditionMatches) || (!Inverse && conditionMatches)))
                {
                    return new ValidationResult(ErrorMessage ?? $"La longueur doit être comprise entre {Minimum} et {Maximum} caractères.");
                }
            }

            return ValidationResult.Success;
        }
    }
}