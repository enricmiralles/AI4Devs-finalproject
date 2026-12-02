using System.ComponentModel.DataAnnotations;

namespace IrregularVerbs.DTO.ValidationExtensions
{
    public class NotEqualAttribute : ValidationAttribute
    {

        private readonly string _otherProperty;
        private readonly string _defaultErrorMessage = "{0} cannot be equal to {1}.";

        public NotEqualAttribute(string otherProperty)
        {
            _otherProperty = otherProperty;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            // get other property value
            var otherPropertyInfo = validationContext.ObjectType.GetProperty(_otherProperty);
            var otherValue = otherPropertyInfo.GetValue(validationContext.ObjectInstance);

            // si alguno de los valores es nulo, no se valida
            if (string.IsNullOrEmpty(value?.ToString()) || string.IsNullOrEmpty(otherValue?.ToString()))
            {
                return ValidationResult.Success;
            }

            var otherPropertyDisplayName = otherPropertyInfo.GetCustomAttributes(typeof(DisplayAttribute), true);
            var otherDisplayName = _otherProperty; // fallback si no hay display name

            if (otherPropertyDisplayName.Length > 0)
            {
                otherDisplayName = ((DisplayAttribute)otherPropertyDisplayName[0]).GetName();
            }

            // verify values
            if (value.ToString().Equals(otherValue.ToString()))
            {
                var errorMessage = !string.IsNullOrEmpty(ErrorMessageString) ? string.Format(ErrorMessageString, validationContext.DisplayName, otherDisplayName) : string.Format(_defaultErrorMessage, validationContext.DisplayName, otherDisplayName);
                return new ValidationResult(errorMessage, new[] { validationContext.MemberName });
            }

            return ValidationResult.Success;
        }
    }
}
