using System;
using System.Globalization;
using System.Windows.Controls;

namespace WPF_noAI.ValidationRules
{
    internal class DateValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, "Ввод обязателен");
            }

            // Проверяем формат dd.MM.yyyy
            if (!DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                return new ValidationResult(false, "Дата должна быть в формате дд.мм.гггг");
            }

            var currentYear = DateTime.Now.Year;
            if (date.Year < 1940 || date.Year > currentYear)
            {
                return new ValidationResult(false, $"Год должен быть между 1940 и {currentYear}");
            }

            return ValidationResult.ValidResult;
        }
    }
}