using System.Windows.Controls;

namespace _12trpo.Validations
{
    public class Email : ValidationRule
    {
        public override ValidationResult Validate(object value, System.Globalization.CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();
            if (input == string.Empty)
            {
                return new ValidationResult(false, "Ввод поля обязателен");
            }
            if (!input.Contains("@") || !input.Contains("."))
            {
                return new ValidationResult(false, "Некорректный формат электронной почты");
            }
            return ValidationResult.ValidResult;
        }
    }
}