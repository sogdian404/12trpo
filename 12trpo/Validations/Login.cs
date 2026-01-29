using System.Globalization;
using System.Windows.Controls;
using _12trpo.Service;

namespace _12trpo.Validations
{
    public class Login : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();
            if (input == string.Empty)
            {
                return new ValidationResult(false, "Ввод поля обязателен");
            }
            if (input.Length < 5)
            {
                return new ValidationResult(false, "Логин должен содержать не менее 5 символов");
            }
            foreach (var user in BaseDbService.Instance.Context.Users)
            {
                if (user.Login == input)
                {
                    return new ValidationResult(false, "Данный логин уже используется");
                }
            }
            return ValidationResult.ValidResult;
        }
    }
}