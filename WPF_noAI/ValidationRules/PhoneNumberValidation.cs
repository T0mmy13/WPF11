using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace WPF_noAI.ValidationRules
{
    internal class PhoneNumberValidation : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, "Ввод обязателен");
            }

            if (input.Length == 11 && input[0] == '8')
            {
                if (input.All(char.IsDigit))
                {
                    return ValidationResult.ValidResult;
                }
                else
                {
                    return new ValidationResult(false, "Номер должен содержать только цифры");
                }
            }

            if (input.Length == 12 && input[0] == '+' && input[1] == '7')
            {
                string digitsOnly = input.Substring(1);
                if (digitsOnly.All(char.IsDigit))
                {
                    return ValidationResult.ValidResult;
                }
                else
                {
                    return new ValidationResult(false, "Номер должен содержать только цифры после +");
                }
            }

            if (input.Length != 11 && input.Length != 12)
            {
                return new ValidationResult(false, "Номер должен содержать 11 цифр (с 8) или 12 символов (с +7)");
            }
            else if (input.Length == 11 && input[0] != '8')
            {
                return new ValidationResult(false, "Номер из 11 цифр должен начинаться с 8");
            }
            else if (input.Length == 12 && (input[0] != '+' || input[1] != '7'))
            {
                return new ValidationResult(false, "Номер из 12 символов должен начинаться с +7");
            }

            return new ValidationResult(false, "Неверный формат номера");
        }
    }
}