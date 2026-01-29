using System.Globalization;
using System.Windows.Controls;

namespace _12trpo.Validations
{
    public class Empty : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (input == string.Empty)
            {
                return new ValidationResult(false, "Ввод поля обязателен");
            }

            return ValidationResult.ValidResult;
        }
    }
}