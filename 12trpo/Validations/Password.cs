using System.Globalization;
using System.Windows.Controls;

namespace _12trpo.Validations
{
    public class Password : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (input == string.Empty)
            {
                return new ValidationResult(false, "Ввод поля обязателен");
            }
            if (input.Length < 8)
            {
                return new ValidationResult(false, "Пароль должен быть не менее 8 символов");
            }
            if (!input.Any(char.IsUpper))
            {
                return new ValidationResult(false, "Пароль должен содержать хотя бы одну заглавную букву");
            }
            if (!input.Any(char.IsLower))
            {
                return new ValidationResult(false, "Пароль должен содержать хотя бы одну букву в нижн. регистре");
            }
            if (!input.Any(char.IsNumber))
            {
                return new ValidationResult(false, "Пароль должен содержать хотя бы одну цифру");
            }
            if (!input.Any(char.IsPunctuation) && !input.Any(char.IsSymbol))
            {
                return new ValidationResult(false, "Пароль должен содержать хотя бы один спец. символ");
            }

            return ValidationResult.ValidResult;
        }
    }
}