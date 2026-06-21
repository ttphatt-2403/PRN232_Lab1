using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.API.Validation
{
    public class MinimumAgeAttribute : ValidationAttribute
    {
        private readonly int _minimumAge;

        public MinimumAgeAttribute(int minimumAge)
        {
            _minimumAge = minimumAge;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not DateTime dateOfBirth)
            {
                return ValidationResult.Success;
            }

            var today = DateTime.Today;
            var age = today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > today.AddYears(-age))
            {
                age--;
            }

            return age >= _minimumAge
                ? ValidationResult.Success
                : new ValidationResult($"Student must be at least {_minimumAge} years old.");
        }
    }
}
